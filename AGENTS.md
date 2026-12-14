
# AGENTS.md — StudioAgenda

## 1. Contexto do projeto

StudioAgenda é uma aplicação de gerenciamento de agendamentos e serviços.

O backend utiliza:
- C# e .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- JWT para autenticação e autorização.

A solução segue uma organização em camadas:

- StudioAgenda.Api: endpoints, controllers e configuração da API.
- StudioAgenda.Application: casos de uso e regras de aplicação.
- StudioAgenda.Domain: entidades e regras de negócio.
- StudioAgenda.Infrastructure: persistência, banco de dados e integrações.
- Shared: componentes e recursos compartilhados.

O frontend está sendo desenvolvido em um repositório separado, utilizando Vue.js.
Atualmente, o frontend não faz parte deste repositório.

Antes de sugerir alterações, consulte a implementação atual. Não presuma que funcionalidades ou classes existem sem verificar o código.

## 2. Prioridades da revisão

Priorize problemas que possam causar:

1. Bugs e erros de lógica.
2. Violação de regras de negócio.
3. Falhas de segurança.
4. Perda ou inconsistência de dados.
5. Erros de autenticação e autorização.
6. Problemas de concorrência.
7. Falhas de integração entre camadas.
8. Problemas de performance relevantes.
9. Regressões em funcionalidades existentes.

Não priorize preferências pessoais de formatação ou estilo.

## 3. Regras de arquitetura

- Respeite a separação de responsabilidades entre as camadas.
- Evite colocar regras de negócio nos controllers.
- Evite dependências desnecessárias do Domain em tecnologias externas.
- Evite duplicação de regras de negócio.
- Preserve os padrões arquiteturais já adotados no projeto.
- Não recomende abstrações ou interfaces sem benefício concreto.
- Não introduza complexidade desnecessária.

## 4. Regras de negócio de agendamentos

Ao revisar funcionalidades relacionadas a agendamentos, verifique:

- Se os relacionamentos entre cliente, profissional e agendamento estão corretos.
- Se a identificação do cliente e do profissional é validada.
- Se datas e horários são tratados corretamente.
- Se o valor do serviço é consistente com a operação realizada.
- Se alterações de agendamento preservam a integridade dos dados.
- Se operações podem gerar estados inválidos.
- Se as regras de disponibilidade e conflitos de horário respeitam os requisitos existentes.

Não considere que agendamentos simultâneos são necessariamente inválidos. Verifique a regra de negócio implementada antes de apontar conflitos.

## 5. Segurança

Verifique especialmente:

- Validação de JWT.
- Autorização baseada em roles e permissões.
- Acesso indevido a recursos de outros usuários.
- Exposição de informações sensíveis.
- Validação de entradas recebidas pela API.
- Proteção contra atribuição indevida de propriedades.
- Tratamento seguro de exceções.
- Uso inadequado de credenciais e connection strings.

Nunca recomende armazenar senhas, tokens ou chaves diretamente no código-fonte.

## 6. Entity Framework Core e SQL Server

Verifique:

- Consultas desnecessariamente complexas.
- Problemas de N+1 queries.
- Uso incorreto de Include e relacionamentos.
- Consultas sem necessidade de tracking.
- Operações assíncronas.
- Integridade referencial.
- Uso correto de transações quando necessário.
- Riscos de atualização ou exclusão indevida de registros.
- Compatibilidade entre entidades e configurações do EF Core.

Não sugira alterações no banco de dados sem considerar migrations e compatibilidade com os dados existentes.

## 7. APIs e contratos

- Verifique se os endpoints utilizam corretamente os métodos HTTP.
- Confira os códigos de resposta.
- Avalie a validação dos DTOs.
- Identifique exposição desnecessária de entidades internas.
- Verifique compatibilidade com os consumidores existentes.
- Evite alterações incompatíveis sem justificativa.

## 8. Testes automatizados

Ao revisar alterações, verifique:

- Se os comportamentos novos possuem testes adequados.
- Se os cenários de erro foram considerados.
- Se regras de negócio importantes estão cobertas.
- Se existem regressões em funcionalidades existentes.
- Se os testes realmente validam o comportamento esperado.

Não exija testes redundantes apenas para aumentar a quantidade de testes.

## 9. Critérios para comentários

Cada apontamento deve:

- Identificar um problema concreto.
- Indicar o arquivo e o trecho relacionado.
- Explicar por que o comportamento é problemático.
- Descrever o impacto possível.
- Sugerir uma solução quando possível.

Classifique a gravidade conforme o impacto real:

- P0: problema crítico que exige correção imediata.
- P1: problema grave que deve ser corrigido antes do merge.
- P2: problema relevante, mas de menor impacto.
- P3: melhoria opcional ou observação de baixa prioridade.

Não invente cenários de falha sem evidências no código.

Não transforme preferências de implementação em bugs.

Se não houver evidência suficiente, faça uma pergunta ou apresente a observação como hipótese, sem classificá-la como defeito confirmado.

## 10. Comportamento esperado do revisor

- Seja técnico, objetivo e específico.
- Considere o contexto completo do projeto.
- Analise o impacto das alterações nos demais módulos.
- Não sugira refatorações fora do escopo sem necessidade.
- Não repita problemas já corrigidos.
- Não aprove automaticamente alterações apenas porque os testes passaram.
- Valorize soluções simples, seguras e de fácil manutenção.

O objetivo é identificar problemas reais, prevenir regressões e melhorar continuamente a qualidade do StudioAgenda.
