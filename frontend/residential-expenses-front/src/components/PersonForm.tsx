import { useState } from "react";
import { api } from "../api/api";

export function PersonForm({ onCreated }: { onCreated: () => void }) {
  const [name, setName] = useState("");
  const [age, setAge] = useState<number>(0);

  const submit = async () => {
    await api.post("/persons", { name, age });
    setName("");
    setAge(0);
    onCreated();
  };

  return (
    <div>
      <h3>Nova Pessoa</h3>
      <input placeholder="Nome" value={name} onChange={e => setName(e.target.value)} />
      <input type="number" placeholder="Idade" value={age} onChange={e => setAge(+e.target.value)} />
      <button onClick={submit}>Salvar</button>
    </div>
  );
}
