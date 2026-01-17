import { useState } from "react";
import { api } from "../api/api";

export function CategoryForm({ onCreated }: { onCreated: () => void }) {
  const [description, setDescription] = useState("");
  const [purpose, setPurpose] = useState("Despesa");

  const submit = async () => {
    await api.post("/categories", {
      description,
      purpose
    });

    setDescription("");
    setPurpose("Despesa");
    onCreated();
  };

  return (
    <div>
      <h3>Nova Categoria</h3>

      <input
        placeholder="Descrição"
        value={description}
        onChange={e => setDescription(e.target.value)}
      />

      <select value={purpose} onChange={e => setPurpose(e.target.value)}>
        <option value="Despesa">Despesa</option>
        <option value="Receita">Receita</option>
        <option value="Ambas">Ambas</option>
      </select>

      <button onClick={submit}>Salvar</button>
    </div>
  );
}
