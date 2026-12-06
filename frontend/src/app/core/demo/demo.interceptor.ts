import { HttpInterceptorFn, HttpParams, HttpResponse } from '@angular/common/http';
import { Observable, of, delay } from 'rxjs';
import {
  DEMO_PROFILE,
  DEMO_REFRESH_TOKEN,
  DEMO_TOKEN,
  demoAuditLogs,
  demoCustomers,
  demoDeliveries,
  demoDrivers,
  demoInspections,
  demoInventory,
  demoVehicles,
  demoWarehouses,
  demoWorkOrders,
  type DemoDelivery,
  type DemoDeliveryStop,
} from './demo-data';

/**
 * Static-demo backend.
 *
 * The `demo` Angular build has no .NET API, database or SignalR hub behind it. This
 * interceptor answers every `/api/**` call from data/demo-data.ts and applies create,
 * update and delete requests to the in-memory arrays, so the deployed demo is fully
 * interactive — refresh the page (or restart the browser) to reset it.
 *
 * Shapes intentionally mirror the backend DTOs. The list endpoints return
 * `{ success, data: PagedResult<T> }`; create endpoints return their new id at the top
 * level (`{ success, vehicleId }`), exactly like the real API.
 */
export const demoApiInterceptor: HttpInterceptorFn = (req, next) => {
  if (!req.url.startsWith('/api')) return next(req);

  const url = req.url.split('?')[0].replace(/^\/api/i, '').replace(/\/+$/, '');
  const segments = url.split('/').filter(Boolean);
  const path = segments.map((s) => s.toLowerCase()).join('/');
  const method = req.method.toUpperCase();
  // Request bodies are untyped in demo mode: components send the same payloads they
  // send to the API, and defaults keep a half-filled inline form valid.
  const body = (req.body ?? {}) as Record<string, any>;
  const now = () => new Date();

  const ok = (payload: unknown, status = 200): Observable<HttpResponse<unknown>> =>
    of(new HttpResponse({ status, body: payload })).pipe(delay(160));
  const fail = (message: string, status = 404): Observable<HttpResponse<unknown>> =>
    of(new HttpResponse({ status, body: { success: false, message } }));

  // ---------------------------------------------------------------- auth & profile
  if (path === 'auth/login' || path === 'auth/refresh' || path === 'auth/register') {
    const userName = path === 'auth/register'
      ? `${body['firstName'] ?? 'Demo'} ${body['lastName'] ?? 'User'}`.trim()
      : DEMO_PROFILE.fullName;
    return ok({
      success: true,
      data: {
        token: DEMO_TOKEN,
        refreshToken: DEMO_REFRESH_TOKEN,
        userId: DEMO_PROFILE.id,
        userName,
        role: DEMO_PROFILE.roles.join(','),
        organizationId: DEMO_PROFILE.organizationId,
        expiresAt: new Date(now().getTime() + 7 * 24 * 3600 * 1000).toISOString(),
      },
    });
  }

  if (path === 'auth/logout') return ok({ success: true });

  if (path === 'users/me' && method === 'GET') {
    return ok({ success: true, data: DEMO_PROFILE });
  }
  if (path === 'users/me' && method === 'PUT') {
    Object.assign(DEMO_PROFILE, body);
    return ok({ success: true, data: DEMO_PROFILE });
  }

  // ---------------------------------------------------------------- dashboard
  if (path === 'dashboard/stats') {
    const activeVehicles = demoVehicles.filter(v => v.status === 'Active').length;
    const availableDrivers = demoDrivers.filter(d => d.status === 'Available').length;
    const pendingDeliveries = demoDeliveries.filter(d => d.status === 'Pending').length;
    const inTransitDeliveries = demoDeliveries.filter(d => d.status === 'InTransit').length;
    const completedDeliveriesToday = demoDeliveries.filter(d => d.status === 'Delivered').length;
    const overdueMaintenance = demoWorkOrders.filter(w => w.status === 'Overdue').length;
    return ok({
      success: true,
      data: {
        totalVehicles: demoVehicles.length,
        activeVehicles,
        totalDrivers: demoDrivers.length,
        availableDrivers,
        pendingDeliveries,
        inTransitDeliveries,
        completedDeliveriesToday,
        overdueMaintenance,
        averageDeliveryTimeHours: 3.4,
        onTimeDeliveryRate: 96.8,
      },
    });
  }

  if (path === 'dashboard/delivery-trends/chart') {
    const labels = Array.from({ length: 30 }, (_, i) => {
      const d = new Date(Date.UTC(2026, 11, 6));
      d.setUTCDate(d.getUTCDate() - (29 - i));
      return `${d.getUTCMonth() + 1}/${d.getUTCDate()}`;
    });
    const values = labels.map((_, i) => 22 + ((i * 7 + 11) % 19));
    const pending = labels.map((_, i) => 2 + ((i * 3) % 5));
    const inTransit = labels.map((_, i) => 4 + ((i * 5) % 7));
    return ok({ success: true, data: { labels, values, pending, inTransit } });
  }

  if (path === 'dashboard/fleet-summary/chart') {
    const labels = ['Active', 'Inactive', 'UnderMaintenance', 'OutOfService'];
    const values = labels.map((status) => demoVehicles.filter(v => v.status === status).length);
    return ok({ success: true, data: { labels, values } });
  }

  // ---------------------------------------------------------------- vehicles
  if (segments[0].toLowerCase() === 'vehicles') {
    const id = Number(segments[1]);
    if (!segments[1] && method === 'GET') {
      return ok(paged(demoVehicles, req.params, ['licensePlate', 'make', 'model', 'vin']));
    }
    if (id && method === 'GET') {
      const vehicle = demoVehicles.find(v => v.id === id);
      return vehicle ? ok({ success: true, data: vehicle }) : fail('Vehicle not found.', 404);
    }
    if (method === 'POST') {
      const newId = nextId(demoVehicles);
      demoVehicles.push({
        id: newId,
        licensePlate: body['licensePlate'] ?? `ATL-${100 + newId}`,
        vin: body['vin'] ?? `DEMO-VIN-${newId}`,
        make: body['make'] ?? 'Demo',
        model: body['model'] ?? 'Asset',
        year: Number(body['year'] ?? 2026),
        type: body['type'] ?? 'Van',
        status: body['status'] ?? 'Active',
        maxWeightKg: Number(body['maxWeightKg'] ?? 1000),
        volumeCubicMeters: Number(body['volumeCubicMeters'] ?? 10),
        fuelType: body['fuelType'] ?? 'Diesel',
        tankCapacityLiters: Number(body['tankCapacityLiters'] ?? 60),
        gpsDeviceId: body['gpsDeviceId'] ?? null,
        currentLatitude: Number(body['currentLatitude'] ?? 40.758),
        currentLongitude: Number(body['currentLongitude'] ?? -73.9855),
        lastPositionUpdate: now().toISOString(),
        notes: body['notes'] ?? null,
        photoUrl: body['photoUrl'] ?? null,
        organizationId: DEMO_PROFILE.organizationId,
        createdAt: now().toISOString(),
      });
      return ok({ success: true, vehicleId: newId });
    }
    if (id && method === 'PUT') {
      const vehicle = demoVehicles.find(v => v.id === id);
      if (vehicle) Object.assign(vehicle, body);
      return ok({ success: true });
    }
    if (id && method === 'DELETE') {
      const idx = demoVehicles.findIndex(v => v.id === id);
      if (idx >= 0) demoVehicles.splice(idx, 1);
      return ok({ success: true });
    }
  }

  // ---------------------------------------------------------------- drivers
  if (segments[0].toLowerCase() === 'drivers') {
    const id = Number(segments[1]);
    if (!segments[1] && method === 'GET') {
      return ok(paged(demoDrivers, req.params, ['fullName', 'employeeNumber', 'email', 'licenseNumber']));
    }
    if (id && method === 'GET') {
      const driver = demoDrivers.find(d => d.id === id);
      return driver ? ok({ success: true, data: driver }) : fail('Driver not found.', 404);
    }
    if (method === 'POST') {
      const newId = nextId(demoDrivers);
      const firstName = body['firstName'] ?? 'New';
      const lastName = body['lastName'] ?? 'Driver';
      demoDrivers.push({
        id: newId,
        userId: newId + 1,
        employeeNumber: body['employeeNumber'] ?? `DRV-2026-${String(newId).padStart(4, '0')}`,
        firstName,
        lastName,
        fullName: `${firstName} ${lastName}`.trim(),
        email: body['email'] ?? `driver${newId}@atlas.example`,
        phone: body['phone'] ?? '',
        status: body['status'] ?? 'Available',
        licenseNumber: body['licenseNumber'] ?? `DL-NY-206-${String(newId).padStart(3, '0')}`,
        licenseClass: body['licenseClass'] ?? 'C',
        licenseIssuedDate: body['licenseIssuedDate'] ?? '2024-01-01',
        licenseExpiryDate: body['licenseExpiryDate'] ?? '2034-01-01',
        dateOfBirth: body['dateOfBirth'] ?? '1990-01-01',
        safetyScore: Number(body['safetyScore'] ?? 90),
        totalDeliveriesCompleted: Number(body['totalDeliveriesCompleted'] ?? 0),
      });
      return ok({ success: true, driverId: newId });
    }
    if (id && method === 'PUT') {
      const driver = demoDrivers.find(d => d.id === id);
      if (driver) {
        Object.assign(driver, body);
        if (body['firstName'] || body['lastName']) {
          driver.fullName = `${driver.firstName} ${driver.lastName}`.trim();
        }
      }
      return ok({ success: true, data: true });
    }
    if (id && method === 'DELETE') {
      const idx = demoDrivers.findIndex(d => d.id === id);
      if (idx >= 0) demoDrivers.splice(idx, 1);
      return ok({ success: true, data: true });
    }
  }

  // ---------------------------------------------------------------- deliveries
  if (segments[0].toLowerCase() === 'deliveries') {
    const id = Number(segments[1]);
    if (!segments[1] && method === 'GET') {
      const statusFilter = req.params.get('statusFilter');
      let items = demoDeliveries;
      if (statusFilter) items = items.filter(d => d.status.toLowerCase() === statusFilter.toLowerCase());
      return ok(paged(items, req.params, ['trackingNumber']));
    }
    if (!segments[1] && method === 'POST') {
      const newId = nextId(demoDeliveries);
      const stops: DemoDeliveryStop[] = Array.isArray(body['stops'])
        ? body['stops'].map((s: any, i: number) => ({
            id: nextId([...demoDeliveries.flatMap(d => d.stops)]) + i,
            stopSequence: Number(s.stopSequence ?? i + 1),
            addressLine1: s.addressLine1 ?? '',
            addressLine2: s.addressLine2,
            city: s.city ?? '',
            stateProvince: s.stateProvince ?? '',
            postalCode: s.postalCode ?? '',
            country: s.country ?? 'US',
            latitude: Number(s.latitude ?? 0),
            longitude: Number(s.longitude ?? 0),
            packagesTotal: Number(s.packagesTotal ?? 1),
            packagesDelivered: 0,
            contactName: s.contactName,
            contactPhone: s.contactPhone,
            status: 'Pending',
          }))
        : [];
      const delivery: DemoDelivery = {
        id: newId,
        trackingNumber: body['trackingNumber'] ?? `DLV-${new Date().toISOString().slice(0, 10).replace(/-/g, '')}-${String(newId).padStart(3, '0')}`,
        status: body['status'] ?? 'Pending',
        scheduledPickupDate: body['scheduledPickupDate'] ?? now().toISOString(),
        actualPickupDate: null,
        scheduledDeliveryDate: body['scheduledDeliveryDate'] ?? now().toISOString(),
        actualDeliveryDate: null,
        priority: Number(body['priority'] ?? 0),
        deliveryType: body['deliveryType'] ?? 'Standard',
        totalWeightKg: Number(body['totalWeightKg'] ?? stops.reduce((t, s) => t + s.packagesTotal, 0) * 15),
        totalPackages: Number(body['totalPackages'] ?? stops.reduce((t, s) => t + s.packagesTotal, 0)),
        assignedDriverId: body['assignedDriverId'] ? Number(body['assignedDriverId']) : undefined,
        customerId: Number(body['customerId'] ?? 1),
        createdAt: now().toISOString(),
        stops,
      };
      demoDeliveries.push(delivery);
      return ok({ success: true, deliveryId: newId });
    }
    if (id && segments[1].toLowerCase() === 'tracking' && segments[2]) {
      const trackingNumber = decodeURIComponent(segments[2]);
      const delivery = demoDeliveries.find(d => d.trackingNumber.toLowerCase() === trackingNumber.toLowerCase());
      return delivery ? ok({ success: true, data: delivery }) : fail('Tracking number not found.', 404);
    }
    if (id && !segments[2] && method === 'GET') {
      const delivery = demoDeliveries.find(d => d.id === id);
      return delivery ? ok({ success: true, data: delivery }) : fail('Delivery not found.', 404);
    }
    if (id && segments[2] === 'status' && method === 'PATCH') {
      const delivery = demoDeliveries.find(d => d.id === id);
      if (delivery) {
        delivery.status = body['newStatus'] ?? delivery.status;
        if (delivery.status === 'Delivered') delivery.actualDeliveryDate = now().toISOString();
      }
      return ok({ success: true });
    }
    if (id && segments[2] === 'stops' && !segments[3]) {
      const delivery = demoDeliveries.find(d => d.id === id);
      if (!delivery) return fail('Delivery not found.', 404);
      if (method === 'POST') {
        const allStops = demoDeliveries.flatMap(d => d.stops);
        const stopId = nextId(allStops);
        const stop: DemoDeliveryStop = {
          id: stopId,
          stopSequence: Number(body['stopSequence'] ?? delivery.stops.length + 1),
          addressLine1: body['addressLine1'] ?? '',
          addressLine2: body['addressLine2'],
          city: body['city'] ?? '',
          stateProvince: body['stateProvince'] ?? '',
          postalCode: body['postalCode'] ?? '',
          country: body['country'] ?? 'US',
          latitude: Number(body['latitude'] ?? 0),
          longitude: Number(body['longitude'] ?? 0),
          packagesTotal: Number(body['packagesTotal'] ?? 1),
          packagesDelivered: 0,
          contactName: body['contactName'],
          contactPhone: body['contactPhone'],
          status: 'Pending',
        };
        delivery.stops.push(stop);
        delivery.totalPackages += stop.packagesTotal;
        return ok({ success: true, stopId });
      }
    }
    if (id && segments[2] === 'stops' && segments[3] && method === 'DELETE') {
      const delivery = demoDeliveries.find(d => d.id === id);
      const stopId = Number(segments[3]);
      if (delivery) {
        const idx = delivery.stops.findIndex(s => s.id === stopId);
        if (idx >= 0) {
          delivery.totalPackages -= delivery.stops[idx].packagesTotal;
          delivery.stops.splice(idx, 1);
        }
      }
      return ok({ success: true, data: true });
    }
  }

  // ---------------------------------------------------------------- customers
  if (segments[0].toLowerCase() === 'customers') {
    const id = Number(segments[1]);
    if (!segments[1] && method === 'GET') {
      return ok(paged(demoCustomers, req.params, ['companyName', 'contactPerson', 'email', 'city']));
    }
    if (id && method === 'GET') {
      const customer = demoCustomers.find(c => c.id === id);
      return customer ? ok({ success: true, data: customer }) : fail('Customer not found.', 404);
    }
    if (method === 'POST') {
      const newId = nextId(demoCustomers);
      demoCustomers.push({
        id: newId,
        companyName: body['companyName'] ?? 'New Customer',
        contactPerson: body['contactPerson'] ?? '',
        email: body['email'] ?? `customer${newId}@atlas.example`,
        phone: body['phone'] ?? '',
        streetAddress: body['streetAddress'] ?? '',
        city: body['city'] ?? '',
        stateProvince: body['stateProvince'] ?? '',
        postalCode: body['postalCode'] ?? '',
        country: body['country'] ?? 'US',
        taxId: body['taxId'],
        creditLimit: Number(body['creditLimit'] ?? 0),
        paymentTerms: body['paymentTerms'] ?? 'Net 30',
        isActive: true,
        organizationId: DEMO_PROFILE.organizationId,
      });
      return ok({ success: true, customerId: newId });
    }
  }

  // ---------------------------------------------------------------- warehouses & inventory
  if (segments[0].toLowerCase() === 'warehouses') {
    const id = Number(segments[1]);
    if (!segments[1] && method === 'GET') {
      return ok(paged(demoWarehouses, req.params, ['name', 'code', 'city', 'managerName']));
    }
    if (id && method === 'GET' && segments[2]?.toLowerCase() === 'inventory') {
      const warehouse = demoWarehouses.find(w => w.id === id);
      if (!warehouse) return fail('Warehouse not found.', 404);
      return ok({ success: true, data: { warehouse, items: demoInventory[id] ?? [] } });
    }
    if (id && method === 'GET') {
      const warehouse = demoWarehouses.find(w => w.id === id);
      return warehouse ? ok({ success: true, data: warehouse }) : fail('Warehouse not found.', 404);
    }
    if (method === 'POST') {
      const newId = nextId(demoWarehouses);
      demoWarehouses.push({
        id: newId,
        name: body['name'] ?? 'New Warehouse',
        code: body['code'] ?? `WH-${String(newId).padStart(3, '0')}`,
        streetAddress: body['streetAddress'] ?? '',
        city: body['city'] ?? '',
        stateProvince: body['stateProvince'] ?? '',
        postalCode: body['postalCode'] ?? '',
        latitude: Number(body['latitude'] ?? 0),
        longitude: Number(body['longitude'] ?? 0),
        totalSquareMeters: Number(body['totalSquareMeters'] ?? 0),
        dockCount: Number(body['dockCount'] ?? 1),
        contactPhone: '',
        managerName: 'Demo manager',
        isActive: true,
        organizationId: DEMO_PROFILE.organizationId,
      });
      demoInventory[newId] = [];
      return ok({ success: true, warehouseId: newId });
    }
  }

  // ---------------------------------------------------------------- maintenance
  if (segments[0].toLowerCase() === 'maintenance') {
    const sub = segments[1]?.toLowerCase();
    if (sub === 'inspections' && method === 'GET') {
      return ok(paged(demoInspections, req.params, ['inspectionNumber', 'vehicleLicensePlate']));
    }
    if (!sub && method === 'GET') {
      return ok(paged(demoWorkOrders, req.params, ['workOrderNumber', 'maintenanceType', 'description']));
    }
    if (!sub && method === 'POST') {
      const newId = nextId(demoWorkOrders);
      demoWorkOrders.push({
        id: newId,
        workOrderNumber: `WO-2026-${String(newId).padStart(4, '0')}`,
        vehicleId: Number(body['vehicleId'] ?? 0),
        status: 'Scheduled',
        maintenanceType: body['maintenanceType'] ?? 'General Service',
        description: body['description'] ?? '',
        priority: Number(body['priority'] ?? 0),
        scheduledDate: body['scheduledDate'] ?? now().toISOString(),
        estimatedCost: Number(body['estimatedCost'] ?? 0),
      });
      return ok({ success: true, workOrderId: newId });
    }
  }

  // ---------------------------------------------------------------- audit log
  if (path === 'auditlog' && method === 'GET') {
    return ok({
      success: true,
      data: {
        items: demoAuditLogs,
        totalCount: demoAuditLogs.length,
        pageNumber: 1,
        pageSize: demoAuditLogs.length,
        totalPages: 1,
        hasPrevious: false,
        hasNext: false,
      },
    });
  }

  // ---------------------------------------------------------------- telemetry
  if (path === 'telemetry/ingest' && method === 'POST') {
    const vehicleId = Number(body['vehicleId'] ?? 0);
    const vehicle = demoVehicles.find(v => v.id === vehicleId);
    if (vehicle) {
      vehicle.currentLatitude = Number(body['latitude'] ?? vehicle.currentLatitude);
      vehicle.currentLongitude = Number(body['longitude'] ?? vehicle.currentLongitude);
      vehicle.lastPositionUpdate = now().toISOString();
    }
    return ok({ success: true, data: { vehicleId } });
  }

  // Anything else under /api is unknown in demo mode; answer locally instead of
  // leaking a request to a static host that cannot answer it.
  return fail(`No demo endpoint for ${req.method} ${req.url}.`, 404);
};

/** Cursor-free paging over the in-memory arrays, matching PagedResult<T>. */
function paged<T extends object>(items: T[], params: HttpParams, searchFields: string[]) {
  const search = (params.get('searchTerm') ?? '').toLowerCase();
  const filtered = search
    ? items.filter(item => searchFields.some(field => String((item as Record<string, unknown>)[field] ?? '').toLowerCase().includes(search)))
    : items;
  const pageNumber = Math.max(1, Number(params.get('pageNumber') ?? 1));
  const pageSize = Math.max(1, Number(params.get('pageSize') ?? 20));
  const totalCount = filtered.length;
  const start = (pageNumber - 1) * pageSize;
  return {
    success: true,
    data: {
      items: filtered.slice(start, start + pageSize),
      totalCount,
      pageNumber,
      pageSize,
      totalPages: Math.ceil(totalCount / pageSize),
      hasPrevious: pageNumber > 1,
      hasNext: pageNumber * pageSize < totalCount,
    },
  };
}

function nextId<T extends { id: number }>(items: T[]): number {
  return items.reduce((max, item) => Math.max(max, item.id), 0) + 1;
}
