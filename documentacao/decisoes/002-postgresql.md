# ADR 002 — PostgreSQL como Banco de Dados Relacional

## Contexto
O backend precisa de integridade transacional, suporte nativo a `timestamptz` (UTC), `UUID`, sequencias monotonicas globais para sincronizacao incremental por cursor e compatibilidade com hospedagem acessivel.

## Decisao
Adotar **PostgreSQL** via driver **Npgsql** e **Entity Framework Core 10**, sem utilizar SQL Server.

## Consequencias
- Sequencia `kairo_sequencia_alteracao` garante ordenacao deterministica no pull incremental sem depender do relogio dos dispositivos.
- Indices compostos e constraints protegem integridade e desempenho desde o MVP.
