export type CategoryPurpose = "Receita" | "Despesa" | "Ambas";

export interface Category {
  id: string;
  description: string;
  purpose: CategoryPurpose;
}
