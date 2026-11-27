export interface Product {
  id: number;
  name: string;
  description: string | null;
  price: number;
  finalPrice: number;
  imageUrl: string | null;
  featured: boolean;
  discount: number;
  hasHappyHour: boolean;
  categoryId: number;
  categoryName: string;
  userId: number;
}

export interface NewProduct {
  name: string;
  description: string | null;
  price: number;
  imageUrl: string | null;
  featured: boolean;
  categoryId: number;
}
