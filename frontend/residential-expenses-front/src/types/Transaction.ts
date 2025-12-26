export type TransactionType = "Receita" | "Despesa";

export interface Transaction {
  id?: string;
  description: string;
  value: number;
  type: TransactionType;
  personId: string;
  categoryId: string;
}
