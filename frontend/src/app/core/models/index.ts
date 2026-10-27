
export interface User {
  id: number;
  firstName: string;
  lastName: string;
  fullName: string;
  email: string;
  phoneNumber?: string;
  profilePictureUrl?: string;
  roles: string[];
  organizationId: number;
}

/// Self-service profile as returned by GET/PUT /api/users/me.
export interface UserProfile extends User {
  preferredLanguage?: string | null;
  timeZone?: string | null;
  isActive: boolean;
}

export interface Vehicle {
  id: number;
  licensePlate: string;
  vin: string;
  make: string;
  model: string;
  year: number;
  type: string;
  status: string;
  maxWeightKg: number;
  currentLatitude?: number;
  currentLongitude?: number;
  lastPositionUpdate?: Date;
  createdAt?: Date;
  /** Returned by the detail endpoint only — the list DTO omits it. */
  volumeCubicMeters?: number;
  fuelType?: string;
}

export interface Driver {
  id: number;
  userId: number;
  employeeNumber: string;
  status: string;
  licenseNumber: string;
  licenseClass: string;
  licenseExpiryDate: Date;
  safetyScore: number;
  totalDeliveriesCompleted: number;
  photoUrl?: string;
}

export interface Delivery {
  id: number;
  trackingNumber: string;
  status: string;
  scheduledPickupDate: Date;
  actualPickupDate?: Date;
  scheduledDeliveryDate: Date;
  actualDeliveryDate?: Date;
  priority: number;
  totalWeightKg: number;
  totalPackages: number;
  assignedDriverId?: number;
  customerId: number;
  stops: DeliveryStop[];
}

export interface DeliveryStop {
  id: number;
  stopSequence: number;
  addressLine1: string;
  city: string;
  stateProvince: string;
  postalCode: string;
  latitude: number;
  longitude: number;
  packagesTotal: number;
  contactName?: string;
  contactPhone?: string;
}

export interface DashboardStats {
  totalVehicles: number;
  activeVehicles: number;
  totalDrivers: number;
  availableDrivers: number;
  pendingDeliveries: number;
  inTransitDeliveries: number;
  completedDeliveriesToday: number;
  overdueMaintenance: number;
  averageDeliveryTimeHours: number;
  onTimeDeliveryRate: number;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPrevious: boolean;
  hasNext: boolean;
}

export interface AuthResponse {
  token: string;
  refreshToken: string;
  userId: number;
  userName: string;
  role: string;
  organizationId?: number;
  expiresAt: Date;
}

export interface WorkOrder {
  id: number;
  workOrderNumber: string;
  vehicleId: number;
  status: string;
  maintenanceType: string;
  description: string;
  priority: number;
  scheduledDate: Date;
  estimatedCost: number;
  actualCost?: number;
}

export interface Warehouse {
  id: number;
  name: string;
  code: string;
  streetAddress: string;
  city: string;
  stateProvince: string;
  latitude: number;
  longitude: number;
  isActive: boolean;
}

export interface Customer {
  id: number;
  companyName: string;
  contactPerson?: string;
  email: string;
  phone: string;
  isActive: boolean;
}

export interface VehicleTelemetry {
  vehicleId: number;
  latitude: number;
  longitude: number;
  speedKmh: number;
  heading: number;
  fuelLevelPercent: number;
  isEngineOn: boolean;
  timestamp: Date;
}
