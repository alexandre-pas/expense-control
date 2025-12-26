import { useEffect, useState } from "react";
import { api } from "../api/api";

interface TotalsByPerson {
  person: string;
  totalReceitas: number;
  totalDespesas: number;
  saldo: number;
}

export function TransactionList() {
  const [totals, setTotals] = useState<TotalsByPerson[]>([]);

  useEffect(() => {
    api.get<TotalsByPerson[]>("/transactions/totals-by-person")
      .then(r => setTotals(r.data));
  }, []);

  const totalReceitas = totals.reduce((s, t) => s + t.totalReceitas, 0);
  const totalDespesas = totals.reduce((s, t) => s + t.totalDespesas, 0);
  const saldoGeral = totalReceitas - totalDespesas;

  return (
    <div>
      <h2>Totais por Pessoa</h2>

      <table>
        <thead>
          <tr>
            <th>Pessoa</th>
            <th>Receitas</th>
            <th>Despesas</th>
            <th>Saldo</th>
          </tr>
        </thead>

        <tbody>
          {totals.map((t, i) => (
            <tr key={i}>
              <td>{t.person}</td>
              <td>R$ {t.totalReceitas}</td>
              <td>R$ {t.totalDespesas}</td>
              <td>R$ {t.saldo}</td>
            </tr>
          ))}
        </tbody>

        <tfoot>
          <tr>
            <th>Total Geral</th>
            <th>R$ {totalReceitas}</th>
            <th>R$ {totalDespesas}</th>
            <th>R$ {saldoGeral}</th>
          </tr>
        </tfoot>
      </table>
    </div>
  );
}
