export interface Restaurant {
  id: number;
  restaurantName: string;
  email: string;
  firstName: string;
  lastName: string;
  address: string;
  phoneNumber: string;
  imageUrl: string | null;
}

export type UpdateRestaurant = Omit<Restaurant, 'id' | 'email'>;

export interface RegisterData extends Omit<Restaurant, 'id'> {
  password: string;
}
