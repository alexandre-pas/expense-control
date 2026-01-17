import { useState } from "react";
import { PersonForm } from "../components/PersonForm";
import { PersonList } from "../components/PersonList";
import { CategoryForm } from "../components/CategoryForm";
import { CategoryList } from "../components/CategoryList";
import { TransactionForm } from "../components/TransactionForm";
import { TransactionList } from "../components/TransactionList";

export function Home() {
  const [, setRefresh] = useState(0);
  const reload = () => setRefresh(v => v + 1);

  return (
    <div style={{ maxWidth: 900, margin: "0 auto" }}>
      <h1>Residential Expenses</h1>

      <PersonForm onCreated={reload} />
      <PersonList />

      <CategoryForm onCreated={reload} />
      <CategoryList />

      <TransactionForm />
      <TransactionList />
    </div>
  );
}
