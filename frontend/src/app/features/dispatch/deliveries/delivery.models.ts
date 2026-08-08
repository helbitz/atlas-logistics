
export interface Delivery {
  id: number;
  trackingNumber: string;
  status: string;
  scheduledPickupDate: Date;
  scheduledDeliveryDate: Date;
  priority: number;
  totalWeightKg: number;
  totalPackages: number;
  assignedDriverId?: number;
  customerId: number;
  stops: { id: number; stopSequence: number; addressLine1: string; city: string; stateProvince: string; postalCode: string; latitude: number; longitude: number; status: string }[];
}
