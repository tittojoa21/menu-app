export interface Category {
  id: number;
  name: string;
  description: string | null;
  imageUrl: string | null;
}

export type NewCategory = Omit<Category, 'id'>;
