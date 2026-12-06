// Mock data for the static demo build.
//
// Everything the SPA can read in demo mode lives here. The data is deliberately shaped
// like the API DTOs (see backend Application DTOs) so components need no demo-specific
// branches: the interceptor only changes where the bytes come from.
//
// The arrays are mutable; the demo interceptor applies create/update/delete requests to
// them, so the public demo is interactive rather than a screenshot with dead buttons.

export interface DemoVehicle {
  id: number;
  licensePlate: string;
  vin: string;
  make: string;
  model: string;
  year: number;
  type: string;
  status: string;
  maxWeightKg: number;
  volumeCubicMeters: number;
  fuelType: string;
  tankCapacityLiters: number;
  gpsDeviceId: string | null;
  currentLatitude: number;
  currentLongitude: number;
  lastPositionUpdate: string;
  notes: string | null;
  photoUrl: string | null;
  organizationId: number;
  createdAt: string;
}

export interface DemoDriver {
  id: number;
  userId: number;
  employeeNumber: string;
  firstName: string;
  lastName: string;
  fullName: string;
  email: string;
  phone: string;
  status: string;
  licenseNumber: string;
  licenseClass: string;
  licenseIssuedDate: string;
  licenseExpiryDate: string;
  dateOfBirth: string;
  safetyScore: number;
  totalDeliveriesCompleted: number;
}

export interface DemoDeliveryStop {
  id: number;
  stopSequence: number;
  addressLine1: string;
  addressLine2?: string;
  city: string;
  stateProvince: string;
  postalCode: string;
  country: string;
  latitude: number;
  longitude: number;
  packagesTotal: number;
  packagesDelivered?: number;
  contactName?: string;
  contactPhone?: string;
  status: string;
}

export interface DemoDelivery {
  id: number;
  trackingNumber: string;
  status: string;
  scheduledPickupDate: string;
  actualPickupDate?: string | null;
  scheduledDeliveryDate: string;
  actualDeliveryDate?: string | null;
  priority: number;
  deliveryType: string;
  totalWeightKg: number;
  totalPackages: number;
  assignedDriverId?: number;
  customerId: number;
  createdAt: string;
  stops: DemoDeliveryStop[];
}

export interface DemoCustomer {
  id: number;
  companyName: string;
  contactPerson: string;
  email: string;
  phone: string;
  streetAddress: string;
  city: string;
  stateProvince: string;
  postalCode: string;
  country: string;
  taxId?: string;
  creditLimit: number;
  paymentTerms: string;
  isActive: boolean;
  organizationId: number;
}

export interface DemoWarehouse {
  id: number;
  name: string;
  code: string;
  streetAddress: string;
  city: string;
  stateProvince: string;
  postalCode: string;
  latitude: number;
  longitude: number;
  totalSquareMeters: number;
  dockCount: number;
  contactPhone: string;
  managerName: string;
  isActive: boolean;
  organizationId: number;
}

export interface DemoInventoryItem {
  id: number;
  sku: string;
  name: string;
  quantityOnHand: number;
  weightKg: number;
  category?: string;
  unitOfMeasure?: string;
  reorderLevel?: number;
  updatedAt: string;
}

export interface DemoWorkOrder {
  id: number;
  workOrderNumber: string;
  vehicleId: number;
  status: string;
  maintenanceType: string;
  description: string;
  priority: number;
  scheduledDate: string;
  estimatedCost: number;
  actualCost?: number;
  vendorName?: string;
}

export interface DemoInspection {
  id: number;
  inspectionNumber: string;
  vehicleId: number;
  driverId: number;
  inspectionType: string;
  passed: boolean;
  inspectionDate: string;
  createdAt: string;
  vehicleLicensePlate: string;
}

export interface DemoAuditLog {
  id: number;
  userId: number;
  action: string;
  entityType: string;
  entityId: number | null;
  oldValues: string | null;
  newValues: string | null;
  createdAt: string;
  createdBy: string;
  updatedBy: string | null;
  updatedAt: string | null;
}

const org = 1;
const seeded = '2026-09-01T09:00:00';

/** Demo session marker. The API-backed build never sees this value. */
export const DEMO_TOKEN = 'demo.atlas.static.session';
export const DEMO_REFRESH_TOKEN = 'demo.atlas.static.refresh';

export const DEMO_USER = {
  id: 1,
  firstName: 'Eran',
  lastName: 'Helbitz',
  fullName: 'Eran Helbitz',
  email: 'demo@atlas.example',
  phoneNumber: '+1 (555) 010-0001',
  profilePictureUrl: undefined,
  roles: ['PlatformOwner'],
  organizationId: org,
};

export const DEMO_PROFILE = {
  ...DEMO_USER,
  preferredLanguage: 'en-US',
  timeZone: 'UTC',
  isActive: true,
};

export const demoVehicles: DemoVehicle[] = [
  { id: 1, licensePlate: 'ATL-101', vin: '1HGCM82633A004101', make: 'Ford', model: 'Transit', year: 2024, type: 'Van', status: 'Active', maxWeightKg: 1200, volumeCubicMeters: 12.5, fuelType: 'Diesel', tankCapacityLiters: 60, gpsDeviceId: 'GPS-1001', currentLatitude: 40.7580, currentLongitude: -73.9855, lastPositionUpdate: '2026-12-06T14:22:00', notes: 'Midtown deliveries', photoUrl: null, organizationId: org, createdAt: seeded },
  { id: 2, licensePlate: 'ATL-102', vin: '1HGCM82633A004102', make: 'Mercedes-Benz', model: 'Sprinter', year: 2023, type: 'Van', status: 'Active', maxWeightKg: 1500, volumeCubicMeters: 16.0, fuelType: 'Diesel', tankCapacityLiters: 70, gpsDeviceId: 'GPS-1002', currentLatitude: 40.7128, currentLongitude: -74.0060, lastPositionUpdate: '2026-12-06T14:25:00', notes: 'Lower Manhattan route', photoUrl: null, organizationId: org, createdAt: seeded },
  { id: 3, licensePlate: 'ATL-103', vin: '1HGCM82633A004103', make: 'Volvo', model: 'FH16', year: 2022, type: 'Truck', status: 'Active', maxWeightKg: 12500, volumeCubicMeters: 45.0, fuelType: 'Diesel', tankCapacityLiters: 300, gpsDeviceId: 'GPS-1003', currentLatitude: 40.6892, currentLongitude: -74.0445, lastPositionUpdate: '2026-12-06T14:18:00', notes: 'Port container runs', photoUrl: null, organizationId: org, createdAt: seeded },
  { id: 4, licensePlate: 'ATL-104', vin: '1HGCM82633A004104', make: 'Isuzu', model: 'NPR', year: 2021, type: 'Truck', status: 'UnderMaintenance', maxWeightKg: 3500, volumeCubicMeters: 20.0, fuelType: 'Diesel', tankCapacityLiters: 90, gpsDeviceId: 'GPS-1004', currentLatitude: 40.7306, currentLongitude: -73.9352, lastPositionUpdate: '2026-12-05T18:40:00', notes: 'Brake service', photoUrl: null, organizationId: org, createdAt: seeded },
  { id: 5, licensePlate: 'ATL-105', vin: '1HGCM82633A004105', make: 'Nissan', model: 'NV200', year: 2024, type: 'Van', status: 'Active', maxWeightKg: 900, volumeCubicMeters: 10.0, fuelType: 'Petrol', tankCapacityLiters: 55, gpsDeviceId: 'GPS-1005', currentLatitude: 40.7484, currentLongitude: -73.9857, lastPositionUpdate: '2026-12-06T14:30:00', notes: 'Courier runs', photoUrl: null, organizationId: org, createdAt: seeded },
  { id: 6, licensePlate: 'ATL-106', vin: '1HGCM82633A004106', make: 'Ford', model: 'F-150', year: 2023, type: 'Flatbed', status: 'Active', maxWeightKg: 1800, volumeCubicMeters: 9.5, fuelType: 'Petrol', tankCapacityLiters: 75, gpsDeviceId: 'GPS-1006', currentLatitude: 40.7614, currentLongitude: -73.9776, lastPositionUpdate: '2026-12-06T14:12:00', notes: 'Heavy parcels', photoUrl: null, organizationId: org, createdAt: seeded },
  { id: 7, licensePlate: 'ATL-107', vin: '1HGCM82633A004107', make: 'ThermoKing', model: 'ColdLine', year: 2021, type: 'RefrigeratedTruck', status: 'Inactive', maxWeightKg: 6000, volumeCubicMeters: 28.0, fuelType: 'Diesel', tankCapacityLiters: 180, gpsDeviceId: null, currentLatitude: 40.6782, currentLongitude: -73.9442, lastPositionUpdate: '2026-11-30T10:00:00', notes: 'Cold chain spare', photoUrl: null, organizationId: org, createdAt: seeded },
  { id: 8, licensePlate: 'ATL-108', vin: '1HGCM82633A004108', make: 'Scania', model: 'G410', year: 2022, type: 'Tanker', status: 'UnderMaintenance', maxWeightKg: 11000, volumeCubicMeters: 38.0, fuelType: 'Diesel', tankCapacityLiters: 320, gpsDeviceId: 'GPS-1008', currentLatitude: 40.7061, currentLongitude: -74.0087, lastPositionUpdate: '2026-12-04T11:15:00', notes: 'Valve replacement', photoUrl: null, organizationId: org, createdAt: seeded },
  { id: 9, licensePlate: 'ATL-109', vin: '1HGCM82633A004109', make: 'Honda', model: 'CB125', year: 2020, type: 'Motorcycle', status: 'OutOfService', maxWeightKg: 150, volumeCubicMeters: 0.6, fuelType: 'Petrol', tankCapacityLiters: 12, gpsDeviceId: null, currentLatitude: 40.8170, currentLongitude: -73.9200, lastPositionUpdate: '2026-11-28T16:20:00', notes: 'Awaiting inspection', photoUrl: null, organizationId: org, createdAt: seeded },
  { id: 10, licensePlate: 'ATL-110', vin: '1HGCM82633A004110', make: 'Toyota', model: 'Prius', year: 2024, type: 'Car', status: 'Active', maxWeightKg: 400, volumeCubicMeters: 3.0, fuelType: 'Hybrid', tankCapacityLiters: 45, gpsDeviceId: 'GPS-1010', currentLatitude: 40.8448, currentLongitude: -73.8648, lastPositionUpdate: '2026-12-06T13:50:00', notes: 'Executive courier', photoUrl: null, organizationId: org, createdAt: seeded },
];

export const demoDrivers: DemoDriver[] = [
  { id: 1, userId: 2, employeeNumber: 'DRV-2026-0001', firstName: 'Marcus', lastName: 'Cole', fullName: 'Marcus Cole', email: 'marcus.cole@atlas.example', phone: '+1-212-555-0122', status: 'Available', licenseNumber: 'DL-NY-206-001', licenseClass: 'C', licenseIssuedDate: '2021-01-15', licenseExpiryDate: '2030-01-15', dateOfBirth: '1987-04-02', safetyScore: 98, totalDeliveriesCompleted: 412 },
  { id: 2, userId: 3, employeeNumber: 'DRV-2026-0002', firstName: 'Priya', lastName: 'Nair', fullName: 'Priya Nair', email: 'priya.nair@atlas.example', phone: '+1-212-555-0133', status: 'OnDuty', licenseNumber: 'DL-NY-206-002', licenseClass: 'D', licenseIssuedDate: '2020-06-10', licenseExpiryDate: '2029-06-10', dateOfBirth: '1991-11-19', safetyScore: 95, totalDeliveriesCompleted: 289 },
  { id: 3, userId: 4, employeeNumber: 'DRV-2026-0003', firstName: 'James', lastName: 'Brennan', fullName: 'James Brennan', email: 'james.brennan@atlas.example', phone: '+1-212-555-0144', status: 'OnDuty', licenseNumber: 'DL-NY-206-003', licenseClass: 'B', licenseIssuedDate: '2018-03-04', licenseExpiryDate: '2031-03-04', dateOfBirth: '1982-07-08', safetyScore: 91, totalDeliveriesCompleted: 561 },
  { id: 4, userId: 5, employeeNumber: 'DRV-2026-0004', firstName: 'Sofia', lastName: 'Reyes', fullName: 'Sofia Reyes', email: 'sofia.reyes@atlas.example', phone: '+1-212-555-0155', status: 'Available', licenseNumber: 'DL-NY-206-004', licenseClass: 'C', licenseIssuedDate: '2022-09-01', licenseExpiryDate: '2030-09-01', dateOfBirth: '1996-02-14', safetyScore: 89, totalDeliveriesCompleted: 173 },
  { id: 5, userId: 6, employeeNumber: 'DRV-2026-0005', firstName: 'Dimitri', lastName: 'Kovacs', fullName: 'Dimitri Kovacs', email: 'dimitri.kovacs@atlas.example', phone: '+1-212-555-0166', status: 'OnBreak', licenseNumber: 'DL-NY-206-005', licenseClass: 'D', licenseIssuedDate: '2019-10-22', licenseExpiryDate: '2028-10-22', dateOfBirth: '1979-12-30', safetyScore: 93, totalDeliveriesCompleted: 638 },
  { id: 6, userId: 7, employeeNumber: 'DRV-2026-0006', firstName: 'Aisha', lastName: 'Bello', fullName: 'Aisha Bello', email: 'aisha.bello@atlas.example', phone: '+1-212-555-0177', status: 'OffDuty', licenseNumber: 'DL-NY-206-006', licenseClass: 'C', licenseIssuedDate: '2023-05-17', licenseExpiryDate: '2031-05-17', dateOfBirth: '1994-08-23', safetyScore: 96, totalDeliveriesCompleted: 101 },
  { id: 7, userId: 8, employeeNumber: 'DRV-2026-0007', firstName: 'Tobias', lastName: 'Lind', fullName: 'Tobias Lind', email: 'tobias.lind@atlas.example', phone: '+1-212-555-0188', status: 'Available', licenseNumber: 'DL-NY-206-007', licenseClass: 'C', licenseIssuedDate: '2024-02-12', licenseExpiryDate: '2032-02-12', dateOfBirth: '2000-03-05', safetyScore: 84, totalDeliveriesCompleted: 48 },
  { id: 8, userId: 9, employeeNumber: 'DRV-2026-0008', firstName: 'Lucia', lastName: 'Moretti', fullName: 'Lucia Moretti', email: 'lucia.moretti@atlas.example', phone: '+1-212-555-0199', status: 'OnDuty', licenseNumber: 'DL-NY-206-008', licenseClass: 'D', licenseIssuedDate: '2017-08-30', licenseExpiryDate: '2027-08-30', dateOfBirth: '1975-06-21', safetyScore: 97, totalDeliveriesCompleted: 902 },
];

export const demoCustomers: DemoCustomer[] = [
  { id: 1, companyName: 'Northwind Traders', contactPerson: 'Jane Doe', email: 'jane.doe@northwind.example', phone: '+1-212-555-0111', streetAddress: '1200 Market St', city: 'New York', stateProvince: 'NY', postalCode: '10018', country: 'US', taxId: 'US-4412-9931', creditLimit: 5000, paymentTerms: 'Net 30', isActive: true, organizationId: org },
  { id: 2, companyName: 'Harbor Supply Co.', contactPerson: 'Owen Park', email: 'owen.park@harbor.example', phone: '+1-212-555-0202', streetAddress: '88 Pier 17', city: 'New York', stateProvince: 'NY', postalCode: '10038', country: 'US', taxId: 'US-9911-2210', creditLimit: 7500, paymentTerms: 'Net 15', isActive: true, organizationId: org },
  { id: 3, companyName: 'Borough Fresh Foods', contactPerson: 'Amara Singh', email: 'amara@boroughfresh.example', phone: '+1-212-555-0311', streetAddress: '415 Atlantic Ave', city: 'Brooklyn', stateProvince: 'NY', postalCode: '11217', country: 'US', taxId: 'US-7733-1029', creditLimit: 12000, paymentTerms: 'Net 30', isActive: true, organizationId: org },
  { id: 4, companyName: 'Crosstown Print Shop', contactPerson: 'Ben Alvarez', email: 'ben.alvarez@crosstownprint.example', phone: '+1-212-555-0412', streetAddress: '210 W 35th St', city: 'New York', stateProvince: 'NY', postalCode: '10001', country: 'US', taxId: 'US-2204-5583', creditLimit: 2500, paymentTerms: 'Due on receipt', isActive: true, organizationId: org },
  { id: 5, companyName: 'Jersey Auto Parts', contactPerson: 'Camila Ortiz', email: 'camila@jerseyauto.example', phone: '+1-201-555-0505', streetAddress: '740 Kennedy Blvd', city: 'Jersey City', stateProvince: 'NJ', postalCode: '07306', country: 'US', taxId: 'US-5581-4040', creditLimit: 9000, paymentTerms: 'Net 30', isActive: true, organizationId: org },
  { id: 6, companyName: 'Queens Building Supply', contactPerson: 'Ravi Patel', email: 'ravi@queensbuild.example', phone: '+1-718-555-0606', streetAddress: '52-10 Queens Blvd', city: 'Queens', stateProvince: 'NY', postalCode: '11377', country: 'US', taxId: 'US-8112-3309', creditLimit: 15000, paymentTerms: 'Net 45', isActive: false, organizationId: org },
];

export const demoWarehouses: DemoWarehouse[] = [
  { id: 1, name: 'Atlas Central Warehouse', code: 'WH-NYC-001', streetAddress: '500 Industrial Way', city: 'New York', stateProvince: 'NY', postalCode: '10013', latitude: 40.7205, longitude: -74.0010, totalSquareMeters: 1200, dockCount: 4, contactPhone: '+1-212-555-0100', managerName: 'Dana Reed', isActive: true, organizationId: org },
  { id: 2, name: 'Brooklyn Fulfilment Hub', code: 'WH-BKL-002', streetAddress: '180 Columbia St', city: 'Brooklyn', stateProvince: 'NY', postalCode: '11231', latitude: 40.6842, longitude: -73.9990, totalSquareMeters: 850, dockCount: 3, contactPhone: '+1-718-555-0200', managerName: 'Molly Chen', isActive: true, organizationId: org },
  { id: 3, name: 'New Jersey Distribution Center', code: 'WH-NJ-003', streetAddress: '1200 Paterson Ave', city: 'Jersey City', stateProvince: 'NJ', postalCode: '07306', latitude: 40.7342, longitude: -74.0751, totalSquareMeters: 2400, dockCount: 8, contactPhone: '+1-201-555-0300', managerName: 'Nikhil Rao', isActive: true, organizationId: org },
  { id: 4, name: 'Queens Overflow Annex', code: 'WH-QNS-004', streetAddress: '35-20 Steinway St', city: 'Queens', stateProvince: 'NY', postalCode: '11103', latitude: 40.7623, longitude: -73.9120, totalSquareMeters: 480, dockCount: 2, contactPhone: '+1-718-555-0400', managerName: 'Grace Kim', isActive: false, organizationId: org },
];

export const demoInventory: Record<number, DemoInventoryItem[]> = {
  1: [
    { id: 1, sku: 'BOX-STD-WH-001', name: 'Cardboard Box 40x40x40', quantityOnHand: 250, weightKg: 0.6, category: 'Packaging', unitOfMeasure: 'each', reorderLevel: 80, updatedAt: '2026-12-06T12:30:00' },
    { id: 2, sku: 'WRAP-BUB-WH-001', name: 'Bubble Wrap Roll', quantityOnHand: 120, weightKg: 2.0, category: 'Packaging', unitOfMeasure: 'roll', reorderLevel: 30, updatedAt: '2026-12-06T12:30:00' },
    { id: 3, sku: 'PALLET-W-WH-001', name: 'Wooden Pallet 120x100', quantityOnHand: 90, weightKg: 25.0, category: 'Equipment', unitOfMeasure: 'each', reorderLevel: 20, updatedAt: '2026-12-06T12:30:00' },
    { id: 4, sku: 'TAPE-IND-WH-001', name: 'Industrial Strapping Tape', quantityOnHand: 200, weightKg: 0.3, category: 'Packaging', unitOfMeasure: 'roll', reorderLevel: 50, updatedAt: '2026-12-06T12:30:00' },
    { id: 5, sku: 'FOAM-PAD-WH-001', name: 'Foam Padding Sheet', quantityOnHand: 150, weightKg: 1.5, category: 'Packaging', unitOfMeasure: 'sheet', reorderLevel: 40, updatedAt: '2026-12-06T12:30:00' },
    { id: 6, sku: 'LABEL-SH-WH-001', name: 'Shipping Label Sheet', quantityOnHand: 500, weightKg: 0.1, category: 'Labels', unitOfMeasure: 'sheet', reorderLevel: 100, updatedAt: '2026-12-06T12:30:00' },
    { id: 7, sku: 'SCAN-HHD-WH-001', name: 'Handheld Scanner', quantityOnHand: 15, weightKg: 0.4, category: 'Equipment', unitOfMeasure: 'each', reorderLevel: 5, updatedAt: '2026-12-06T12:30:00' },
    { id: 8, sku: 'GLOVES-S-WH-001', name: 'Safety Gloves (pair)', quantityOnHand: 300, weightKg: 0.1, category: 'Safety', unitOfMeasure: 'pair', reorderLevel: 60, updatedAt: '2026-12-06T12:30:00' },
  ],
  2: [
    { id: 9, sku: 'BIN-PLAST-002', name: 'Plastic Storage Bin 60L', quantityOnHand: 180, weightKg: 1.8, category: 'Equipment', unitOfMeasure: 'each', reorderLevel: 40, updatedAt: '2026-12-05T09:00:00' },
    { id: 10, sku: 'STRETCH-FILM-002', name: 'Stretch Film 500m', quantityOnHand: 75, weightKg: 2.4, category: 'Packaging', unitOfMeasure: 'roll', reorderLevel: 25, updatedAt: '2026-12-05T09:00:00' },
    { id: 11, sku: 'TONER-LBL-002', name: 'Thermal Label Roll', quantityOnHand: 60, weightKg: 0.9, category: 'Labels', unitOfMeasure: 'roll', reorderLevel: 20, updatedAt: '2026-12-05T09:00:00' },
    { id: 12, sku: 'SHELF-BRK-002', name: 'Shelving Bracket', quantityOnHand: 140, weightKg: 0.5, category: 'Equipment', unitOfMeasure: 'each', reorderLevel: 30, updatedAt: '2026-12-05T09:00:00' },
  ],
  3: [
    { id: 13, sku: 'PALLET-PLAST-003', name: 'Plastic Pallet 120x100', quantityOnHand: 320, weightKg: 14.0, category: 'Equipment', unitOfMeasure: 'each', reorderLevel: 60, updatedAt: '2026-12-04T15:45:00' },
    { id: 14, sku: 'CABLE-TIE-003', name: 'Cable Tie 300mm', quantityOnHand: 800, weightKg: 0.02, category: 'Hardware', unitOfMeasure: 'each', reorderLevel: 100, updatedAt: '2026-12-04T15:45:00' },
    { id: 15, sku: 'BOX-LRG-003', name: 'Cardboard Box 60x60x60', quantityOnHand: 410, weightKg: 1.1, category: 'Packaging', unitOfMeasure: 'each', reorderLevel: 80, updatedAt: '2026-12-04T15:45:00' },
    { id: 16, sku: 'SCALE-PLT-003', name: 'Platform Scale 200kg', quantityOnHand: 12, weightKg: 8.0, category: 'Equipment', unitOfMeasure: 'each', reorderLevel: 4, updatedAt: '2026-12-04T15:45:00' },
    { id: 17, sku: 'HELM-SAF-003', name: 'Safety Helmet', quantityOnHand: 95, weightKg: 0.6, category: 'Safety', unitOfMeasure: 'each', reorderLevel: 20, updatedAt: '2026-12-04T15:45:00' },
  ],
  4: [
    { id: 18, sku: 'CONF-SP-004', name: 'Corner Protection Strip', quantityOnHand: 220, weightKg: 0.3, category: 'Packaging', unitOfMeasure: 'each', reorderLevel: 40, updatedAt: '2026-12-02T10:15:00' },
    { id: 19, sku: 'SACK-PP-004', name: 'PP Courier Sack', quantityOnHand: 540, weightKg: 0.15, category: 'Packaging', unitOfMeasure: 'each', reorderLevel: 100, updatedAt: '2026-12-02T10:15:00' },
    { id: 20, sku: 'CART-RC-004', name: 'Route Cart', quantityOnHand: 24, weightKg: 4.2, category: 'Equipment', unitOfMeasure: 'each', reorderLevel: 6, updatedAt: '2026-12-02T10:15:00' },
  ],
};

function stop(id: number, seq: number, address: string, city: string, state: string, zip: string, lat: number, lng: number, packages: number, status: string): DemoDeliveryStop {
  return { id, stopSequence: seq, addressLine1: address, city, stateProvince: state, postalCode: zip, country: 'US', latitude: lat, longitude: lng, packagesTotal: packages, contactName: 'Dispatch desk', contactPhone: '+1-212-555-0190', status };
}

export const demoDeliveries: DemoDelivery[] = [
  { id: 1, trackingNumber: 'DLV-20261206-A1B2C', status: 'InTransit', scheduledPickupDate: '2026-12-06T08:00:00', actualPickupDate: '2026-12-06T08:14:00', scheduledDeliveryDate: '2026-12-06T16:30:00', priority: 1, deliveryType: 'Standard', totalWeightKg: 240, totalPackages: 12, assignedDriverId: 2, customerId: 1, createdAt: '2026-12-05T17:10:00', stops: [stop(1, 1, '400 Pike St', 'New York', 'NY', '10014', 40.7201, -73.9901, 6, 'Arrived'), stop(2, 2, '88 Pier 17', 'New York', 'NY', '10038', 40.7102, -74.0060, 6, 'Pending')] },
  { id: 2, trackingNumber: 'DLV-20261206-D3E4F', status: 'InTransit', scheduledPickupDate: '2026-12-06T07:30:00', actualPickupDate: '2026-12-06T07:45:00', scheduledDeliveryDate: '2026-12-06T15:20:00', priority: 2, deliveryType: 'Express', totalWeightKg: 95, totalPackages: 8, assignedDriverId: 3, customerId: 2, createdAt: '2026-12-05T17:20:00', stops: [stop(3, 1, '180 Columbia St', 'Brooklyn', 'NY', '11231', 40.6842, -73.9990, 4, 'Arrived'), stop(4, 2, '415 Atlantic Ave', 'Brooklyn', 'NY', '11217', 40.6873, -73.9420, 4, 'Pending')] },
  { id: 3, trackingNumber: 'DLV-20261206-G5H6I', status: 'Scheduled', scheduledPickupDate: '2026-12-07T09:00:00', scheduledDeliveryDate: '2026-12-07T18:00:00', priority: 0, deliveryType: 'Standard', totalWeightKg: 410, totalPackages: 20, assignedDriverId: 8, customerId: 3, createdAt: '2026-12-05T18:30:00', stops: [stop(5, 1, '1200 Paterson Ave', 'Jersey City', 'NJ', '07306', 40.7342, -74.0751, 10, 'Pending'), stop(6, 2, '740 Kennedy Blvd', 'Jersey City', 'NJ', '07306', 40.7310, -74.0720, 10, 'Pending')] },
  { id: 4, trackingNumber: 'DLV-20261207-J7K8L', status: 'Pending', scheduledPickupDate: '2026-12-08T08:30:00', scheduledDeliveryDate: '2026-12-08T17:00:00', priority: 1, deliveryType: 'Standard', totalWeightKg: 150, totalPackages: 9, customerId: 4, createdAt: '2026-12-06T10:05:00', stops: [stop(7, 1, '210 W 35th St', 'New York', 'NY', '10001', 40.7489, -73.9920, 5, 'Pending'), stop(8, 2, '500 Industrial Way', 'New York', 'NY', '10013', 40.7205, -74.0010, 4, 'Pending')] },
  { id: 5, trackingNumber: 'DLV-20261207-M9N0P', status: 'Delivered', scheduledPickupDate: '2026-12-05T08:00:00', actualPickupDate: '2026-12-05T08:05:00', scheduledDeliveryDate: '2026-12-05T14:00:00', actualDeliveryDate: '2026-12-05T13:42:00', priority: 2, deliveryType: 'Express', totalWeightKg: 60, totalPackages: 4, assignedDriverId: 5, customerId: 5, createdAt: '2026-12-04T16:40:00', stops: [stop(9, 1, '30 Hudson Yards', 'New York', 'NY', '10001', 40.7539, -74.0026, 2, 'Delivered'), stop(10, 2, '52-10 Queens Blvd', 'Queens', 'NY', '11377', 40.7561, -73.9231, 2, 'Delivered')] },
  { id: 6, trackingNumber: 'DLV-20261205-Q1R2S', status: 'Delivered', scheduledPickupDate: '2026-12-04T09:15:00', actualPickupDate: '2026-12-04T09:20:00', scheduledDeliveryDate: '2026-12-04T19:00:00', actualDeliveryDate: '2026-12-04T18:21:00', priority: 0, deliveryType: 'Standard', totalWeightKg: 720, totalPackages: 34, assignedDriverId: 1, customerId: 2, createdAt: '2026-12-03T14:25:00', stops: [stop(11, 1, '180 Columbia St', 'Brooklyn', 'NY', '11231', 40.6842, -73.9990, 17, 'Delivered'), stop(12, 2, '1200 Market St', 'New York', 'NY', '10018', 40.7510, -73.9980, 17, 'Delivered')] },
  { id: 7, trackingNumber: 'DLV-20261207-T3U4V', status: 'Failed', scheduledPickupDate: '2026-12-06T11:00:00', actualPickupDate: '2026-12-06T11:10:00', scheduledDeliveryDate: '2026-12-06T18:30:00', priority: 1, deliveryType: 'Standard', totalWeightKg: 300, totalPackages: 15, assignedDriverId: 4, customerId: 4, createdAt: '2026-12-05T13:30:00', stops: [stop(13, 1, '210 W 35th St', 'New York', 'NY', '10001', 40.7489, -73.9920, 15, 'Failed')] },
  { id: 8, trackingNumber: 'DLV-20261208-W5X6Y', status: 'Scheduled', scheduledPickupDate: '2026-12-09T08:30:00', scheduledDeliveryDate: '2026-12-09T16:45:00', priority: 0, deliveryType: 'Standard', totalWeightKg: 180, totalPackages: 10, assignedDriverId: 7, customerId: 6, createdAt: '2026-12-06T11:40:00', stops: [stop(14, 1, '52-10 Queens Blvd', 'Queens', 'NY', '11377', 40.7561, -73.9231, 5, 'Pending'), stop(15, 2, '35-20 Steinway St', 'Queens', 'NY', '11103', 40.7623, -73.9120, 5, 'Pending')] },
  { id: 9, trackingNumber: 'DLV-20261208-Z7A8B', status: 'Pending', scheduledPickupDate: '2026-12-10T09:30:00', scheduledDeliveryDate: '2026-12-10T18:00:00', priority: 2, deliveryType: 'Express', totalWeightKg: 120, totalPackages: 6, customerId: 5, createdAt: '2026-12-06T12:20:00', stops: [stop(16, 1, '740 Kennedy Blvd', 'Jersey City', 'NJ', '07306', 40.7310, -74.0720, 6, 'Pending')] },
  { id: 10, trackingNumber: 'DLV-20261206-C9D0E', status: 'InTransit', scheduledPickupDate: '2026-12-06T10:00:00', actualPickupDate: '2026-12-06T10:10:00', scheduledDeliveryDate: '2026-12-06T17:15:00', priority: 1, deliveryType: 'Standard', totalWeightKg: 260, totalPackages: 11, assignedDriverId: 3, customerId: 1, createdAt: '2026-12-05T19:05:00', stops: [stop(17, 1, '500 Industrial Way', 'New York', 'NY', '10013', 40.7205, -74.0010, 3, 'Arrived'), stop(18, 2, '400 Pike St', 'New York', 'NY', '10014', 40.7201, -73.9901, 4, 'Pending'), stop(19, 3, '88 Pier 17', 'New York', 'NY', '10038', 40.7102, -74.0060, 4, 'Pending')] },
];

export const demoWorkOrders: DemoWorkOrder[] = [
  { id: 1, workOrderNumber: 'WO-2026-0001', vehicleId: 4, status: 'InProgress', maintenanceType: 'Brake Inspection', description: 'Front brake pads and rotors, brake fluid flush', priority: 2, scheduledDate: '2026-12-05T09:00:00', estimatedCost: 480, actualCost: 460, vendorName: 'Hudson Fleet Services' },
  { id: 2, workOrderNumber: 'WO-2026-0002', vehicleId: 8, status: 'Overdue', maintenanceType: 'Valve Replacement', description: 'Replace tank discharge valve and pressure test', priority: 3, scheduledDate: '2026-12-02T08:00:00', estimatedCost: 1250, vendorName: 'Metro Tank Works' },
  { id: 3, workOrderNumber: 'WO-2026-0003', vehicleId: 1, status: 'Scheduled', maintenanceType: 'Oil Change', description: 'Full synthetic oil change and filter replacement', priority: 0, scheduledDate: '2026-12-12T10:00:00', estimatedCost: 180, vendorName: 'Hudson Fleet Services' },
  { id: 4, workOrderNumber: 'WO-2026-0004', vehicleId: 3, status: 'Completed', maintenanceType: 'Tyre Rotation', description: 'Rotate tyres and inspect tread depth', priority: 1, scheduledDate: '2026-11-28T09:30:00', estimatedCost: 220, actualCost: 220, vendorName: 'Portside Tyre Co.' },
  { id: 5, workOrderNumber: 'WO-2026-0005', vehicleId: 5, status: 'Scheduled', maintenanceType: 'Annual Inspection', description: 'Annual safety and emissions inspection', priority: 1, scheduledDate: '2026-12-15T13:00:00', estimatedCost: 350, vendorName: 'NY State Inspection Center' },
  { id: 6, workOrderNumber: 'WO-2026-0006', vehicleId: 6, status: 'Cancelled', maintenanceType: 'Wheel Alignment', description: 'Alignment postponed until after the peak season', priority: 0, scheduledDate: '2026-12-20T11:00:00', estimatedCost: 140, vendorName: 'Hudson Fleet Services' },
];

export const demoInspections: DemoInspection[] = [
  { id: 1, inspectionNumber: 'INS-2026-0001', vehicleId: 1, driverId: 1, inspectionType: 'PreTrip', passed: true, inspectionDate: '2026-12-06T07:15:00', createdAt: '2026-12-06T07:20:00', vehicleLicensePlate: 'ATL-101' },
  { id: 2, inspectionNumber: 'INS-2026-0002', vehicleId: 2, driverId: 2, inspectionType: 'PreTrip', passed: true, inspectionDate: '2026-12-06T07:30:00', createdAt: '2026-12-06T07:35:00', vehicleLicensePlate: 'ATL-102' },
  { id: 3, inspectionNumber: 'INS-2026-0003', vehicleId: 3, driverId: 3, inspectionType: 'PreTrip', passed: false, inspectionDate: '2026-12-05T06:45:00', createdAt: '2026-12-05T06:50:00', vehicleLicensePlate: 'ATL-103' },
  { id: 4, inspectionNumber: 'INS-2026-0004', vehicleId: 5, driverId: 5, inspectionType: 'PostTrip', passed: true, inspectionDate: '2026-12-04T18:30:00', createdAt: '2026-12-04T18:35:00', vehicleLicensePlate: 'ATL-105' },
  { id: 5, inspectionNumber: 'INS-2026-0005', vehicleId: 8, driverId: 8, inspectionType: 'DOT', passed: false, inspectionDate: '2026-12-01T10:00:00', createdAt: '2026-12-01T10:10:00', vehicleLicensePlate: 'ATL-108' },
  { id: 6, inspectionNumber: 'INS-2026-0006', vehicleId: 10, driverId: 7, inspectionType: 'Annual', passed: true, inspectionDate: '2026-11-30T09:00:00', createdAt: '2026-11-30T09:12:00', vehicleLicensePlate: 'ATL-110' },
];

export const demoAuditLogs: DemoAuditLog[] = [
  { id: 1, userId: 1, action: 'Created', entityType: 'Vehicle', entityId: 1, oldValues: null, newValues: 'licensePlate=ATL-101; status=Active', createdAt: '2026-11-20T09:12:00', createdBy: '1', updatedBy: null, updatedAt: null },
  { id: 2, userId: 1, action: 'Created', entityType: 'Driver', entityId: 1, oldValues: null, newValues: 'employeeNumber=DRV-2026-0001', createdAt: '2026-11-20T09:25:00', createdBy: '1', updatedBy: null, updatedAt: null },
  { id: 3, userId: 1, action: 'Updated', entityType: 'Vehicle', entityId: 2, oldValues: 'status=Inactive', newValues: 'status=Active', createdAt: '2026-11-24T14:02:00', createdBy: '1', updatedBy: null, updatedAt: null },
  { id: 4, userId: 1, action: 'Created', entityType: 'Customer', entityId: 1, oldValues: null, newValues: 'companyName=Northwind Traders', createdAt: '2026-11-25T10:40:00', createdBy: '1', updatedBy: null, updatedAt: null },
  { id: 5, userId: 1, action: 'Created', entityType: 'Delivery', entityId: 1, oldValues: null, newValues: 'status=Pending; packages=12', createdAt: '2026-11-27T16:10:00', createdBy: '1', updatedBy: null, updatedAt: null },
  { id: 6, userId: 1, action: 'Updated', entityType: 'Delivery', entityId: 1, oldValues: 'status=Pending', newValues: 'status=InTransit', createdAt: '2026-11-28T08:15:00', createdBy: '1', updatedBy: null, updatedAt: null },
  { id: 7, userId: 1, action: 'Created', entityType: 'Warehouse', entityId: 1, oldValues: null, newValues: 'code=WH-NYC-001', createdAt: '2026-11-29T11:30:00', createdBy: '1', updatedBy: null, updatedAt: null },
  { id: 8, userId: 1, action: 'Created', entityType: 'WorkOrder', entityId: 1, oldValues: null, newValues: 'maintenanceType=Brake Inspection', createdAt: '2026-12-01T12:05:00', createdBy: '1', updatedBy: null, updatedAt: null },
  { id: 9, userId: 1, action: 'Updated', entityType: 'WorkOrder', entityId: 1, oldValues: 'status=Scheduled', newValues: 'status=InProgress', createdAt: '2026-12-03T09:50:00', createdBy: '1', updatedBy: null, updatedAt: null },
  { id: 10, userId: 1, action: 'Created', entityType: 'Delivery', entityId: 5, oldValues: null, newValues: 'status=Scheduled; priority=2', createdAt: '2026-12-04T13:30:00', createdBy: '1', updatedBy: null, updatedAt: null },
  { id: 11, userId: 1, action: 'Updated', entityType: 'Delivery', entityId: 5, oldValues: 'status=InTransit', newValues: 'status=Delivered', createdAt: '2026-12-05T13:42:00', createdBy: '1', updatedBy: null, updatedAt: null },
  { id: 12, userId: 1, action: 'Created', entityType: 'Inspection', entityId: 1, oldValues: null, newValues: 'passed=true', createdAt: '2026-12-06T07:20:00', createdBy: '1', updatedBy: null, updatedAt: null },
  { id: 13, userId: 1, action: 'Updated', entityType: 'Vehicle', entityId: 4, oldValues: 'status=Active', newValues: 'status=UnderMaintenance', createdAt: '2026-12-05T18:40:00', createdBy: '1', updatedBy: null, updatedAt: null },
  { id: 14, userId: 2, action: 'Created', entityType: 'Delivery', entityId: 10, oldValues: null, newValues: 'status=Pending; packages=11', createdAt: '2026-12-05T19:05:00', createdBy: '2', updatedBy: null, updatedAt: null },
  { id: 15, userId: 3, action: 'Updated', entityType: 'Delivery', entityId: 2, oldValues: 'status=Scheduled', newValues: 'status=InTransit', createdAt: '2026-12-06T07:45:00', createdBy: '3', updatedBy: null, updatedAt: null },
  { id: 16, userId: 1, action: 'Deleted', entityType: 'Customer', entityId: 6, oldValues: 'companyName=Queens Building Supply', newValues: null, createdAt: '2026-11-30T15:00:00', createdBy: '1', updatedBy: null, updatedAt: null },
  { id: 17, userId: 1, action: 'Updated', entityType: 'Vehicle', entityId: 8, oldValues: 'status=Active', newValues: 'status=UnderMaintenance', createdAt: '2026-12-04T11:15:00', createdBy: '1', updatedBy: null, updatedAt: null },
  { id: 18, userId: 1, action: 'Created', entityType: 'Customer', entityId: 4, oldValues: null, newValues: 'companyName=Crosstown Print Shop', createdAt: '2026-11-22T09:20:00', createdBy: '1', updatedBy: null, updatedAt: null },
  { id: 19, userId: 1, action: 'Created', entityType: 'Warehouse', entityId: 3, oldValues: null, newValues: 'code=WH-NJ-003', createdAt: '2026-11-26T14:40:00', createdBy: '1', updatedBy: null, updatedAt: null },
  { id: 20, userId: 1, action: 'Updated', entityType: 'Inspection', entityId: 5, oldValues: 'passed=true', newValues: 'passed=false', createdAt: '2026-12-01T10:10:00', createdBy: '1', updatedBy: null, updatedAt: null },
];
