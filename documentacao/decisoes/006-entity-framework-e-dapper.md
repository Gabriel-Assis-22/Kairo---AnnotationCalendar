# ADR 006 — Entity Framework Core como Padrao e Dapper Apenas Sob Medicao

## Contexto
E necessario equilibrar produtividade, seguranca contra SQL injection, evolucao de schema e desempenho real no PostgreSQL.

## Decisao
Utilizar **Entity Framework Core** em 100% do MVP (com `AsNoTracking`, paginacao obrigatoria, projecoes e indices compostos). Nao adicionar o pacote `Dapper` nem criar `Repositorios/Dapper/` nesta fase.

## Consequencias
- Menos dependencias e manutencao mais simples.
- Dapper podera ser introduzido futuramente apenas apos medicao real, analise de SQL gerado pelo EF Core, `EXPLAIN ANALYZE` no PostgreSQL e revisao de indices.
