import { useEffect, useState } from "react";
import { api } from "../api/api";
import type { Category } from "../types/Category";

export function CategoryList() {
  const [categories, setCategories] = useState<Category[]>([]);

  const load = () => {
    api.get<Category[]>("/categories")
      .then(r => setCategories(r.data));
  };

  useEffect(load, []);

  return (
    <div>
      <h3>Categorias</h3>

      <ul>
        {categories.map(c => (
          <li key={c.id}>
            {c.description} — <strong>{c.purpose}</strong>
          </li>
        ))}
      </ul>
    </div>
  );
}
