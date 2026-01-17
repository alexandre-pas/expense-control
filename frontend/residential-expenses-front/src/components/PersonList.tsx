import { useEffect, useState } from "react";
import { api } from "../api/api";
import type { Person } from "../types/Person";

export function PersonList() {
  const [people, setPeople] = useState<Person[]>([]);

  const load = () => {
    api.get<Person[]>("/persons").then(r => setPeople(r.data));
  };

  const remove = async (id: string) => {
    await api.delete(`/persons/${id}`);
    load();
  };

  useEffect(load, []);

  return (
    <div>
      <h3>Pessoas</h3>
      <ul>
        {people.map(p => (
          <li key={p.id}>
            {p.name} ({p.age} anos)
            <button onClick={() => remove(p.id)}>Excluir</button>
          </li>
        ))}
      </ul>
    </div>
  );
}
