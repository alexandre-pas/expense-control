import { useEffect, useState } from "react";
import { api } from "../api/api";
import type { TransactionType } from "../types/Transaction"
import type { Person } from "../types/Person";
import type { Category } from "../types/Category";

export function TransactionForm() {
  const [description, setDescription] = useState("");
  const [value, setValue] = useState(0);
  const [type, setType] = useState<TransactionType>("Despesa");
  const [personId, setPersonId] = useState("");
  const [categoryId, setCategoryId] = useState("");

  const [people, setPeople] = useState<Person[]>([]);
  const [categories, setCategories] = useState<Category[]>([]);

  useEffect(() => {
    api.get<Person[]>("/persons").then(r => setPeople(r.data));
    api.get<Category[]>("/categories").then(r => setCategories(r.data));
  }, []);

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();

    await api.post("/transactions", {
      description,
      value,
      type,
      personId,
      categoryId,
    });

    alert("Transação criada!");
    setDescription("");
    setValue(0);
  }

  return (
    <form onSubmit={handleSubmit} style={{ marginBottom: 30 }}>
      <h2>Nova Transação</h2>

      <input
        placeholder="Descrição"
        value={description}
        onChange={e => setDescription(e.target.value)}
        required
      />

      <input
        type="number"
        placeholder="Valor"
        value={value}
        onChange={e => setValue(Number(e.target.value))}
        required
      />

      <select value={type} onChange={e => setType(e.target.value as TransactionType)}>
        <option value="Receita">Receita</option>
        <option value="Despesa">Despesa</option>
      </select>

      <select value={personId} onChange={e => setPersonId(e.target.value)} required>
        <option value="">Pessoa</option>
        {people.map(p => (
          <option key={p.id} value={p.id}>{p.name}</option>
        ))}
      </select>

      <select value={categoryId} onChange={e => setCategoryId(e.target.value)} required>
        <option value="">Categoria</option>
        {categories.map(c => (
          <option key={c.id} value={c.id}>{c.description}</option>
        ))}
      </select>

      <button type="submit">Salvar</button>
    </form>
  );
}
