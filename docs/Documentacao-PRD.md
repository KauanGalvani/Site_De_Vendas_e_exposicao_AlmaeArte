# PRD — Alma E Arte

Versão: 0.8

Documento: Product Requirements Document

Histórico da versão: versão 0.8 — documentação alinhada à implementação atual: compra simulada com várias obras, validação pela API e armazenamento temporário em memória. Não inclui pagamentos reais nem banco de dados.

## 1. Resumo executivo

O Alma E Arte será uma plataforma web destinada à apresentação e divulgação do trabalho artístico de uma artista.

O objetivo é reunir em um único espaço informações sobre a artista, sua história, sua trajetória e suas produções, permitindo que visitantes conheçam seu trabalho e explorem suas obras por meio de uma galeria.

A plataforma contará com informações e imagens das obras, incluindo descrições e preços quando disponíveis. Os interessados poderão entrar em contato com a artista pelo Instagram para demonstrar interesse em uma obra ou solicitar encomendas personalizadas.

Na primeira versão, além da apresentação e divulgação do trabalho artístico, o site permitirá que o visitante realize uma compra simulada de uma ou mais obras. Essa funcionalidade terá finalidade demonstrativa: a API validará a solicitação e manterá o registro em memória durante sua execução, sem realizar pagamento real, cobrança ou movimentação financeira.

A plataforma não utilizará serviços externos de pagamento. A compra simulada não representa uma venda financeira efetiva nem garante disponibilidade, envio ou entrega da obra. O contato com a artista pelo Instagram continuará disponível para dúvidas e encomendas personalizadas.

Futuramente, o projeto poderá evoluir para uma plataforma comercial, com recursos adicionais de gerenciamento e venda efetiva de obras.

## 2. Contexto e problema

A artista possui presença nas redes sociais, principalmente no Instagram e no TikTok, onde divulga suas produções e compartilha parte de seu trabalho.

Seu contato com a arte começou ainda na infância, com incentivo dos pais e do irmão mais velho. Ao longo do tempo, a arte tornou-se uma forma de expressão, permitindo representar sentimentos, experiências e diferentes momentos de sua vida.

Suas produções envolvem diferentes técnicas e materiais, como aquarela, pintura em tela, desenhos em papel Canson, mandalas e peças decorativas em MDF, além de trabalhos que combinam técnicas, como costura e desenho.

Atualmente, a divulgação das obras acontece principalmente pelas redes sociais. Entretanto, as publicações e os stories acabam distribuindo as produções em diferentes conteúdos, o que pode dificultar a organização e a consulta das obras por pessoas interessadas.

Além disso, registrar os processos de criação e manter uma frequência constante de publicações pode representar um desafio.

Diante desse cenário, o Alma E Arte propõe reunir a apresentação da artista e suas produções em uma plataforma própria, oferecendo um espaço organizado para conhecer sua trajetória e visualizar suas obras.

O site também permitirá que visitantes acessem o Instagram da artista para conversar diretamente com ela sobre obras disponíveis e encomendas personalizadas.

## 3. Objetivos e métricas de sucesso

### 3.1 Objetivos principais

- Apresentar a artista, sua história, trajetória e identidade artística.
- Divulgar e organizar suas produções em uma galeria digital.
- Disponibilizar informações sobre as obras, incluindo imagens, descrições e preços quando aplicável.

### 3.2 Objetivos complementares

- Facilitar o contato entre visitantes e artista por meio do Instagram.
- Divulgar as redes sociais da artista.
- Complementar a presença digital que ela já possui.

### 3.3 Métricas de sucesso

O sucesso da primeira versão será avaliado considerando:
- Apresentação clara das informações sobre a artista.
- Organização e visualização adequada das obras.
- Facilidade de navegação pela plataforma.
- Funcionamento correto dos links para Instagram e TikTok.
- Funcionamento adequado em computadores e dispositivos móveis.
- Funcionamento do fluxo de compra simulada e registro temporário da operação em memória.
A avaliação será realizada por meio de testes automatizados e validação da experiência de navegação. A compra simulada será avaliada pela conclusão do fluxo, sem depender de vendas ou pagamentos reais.

## 4. Público-alvo e stakeholders

### 4.1 Público-alvo

A plataforma será direcionada a:

- Pessoas interessadas em arte e trabalhos artesanais.
- Possíveis compradores interessados nas produções da artista.
- Pessoas que procuram obras personalizadas ou encomendas.
- Seguidores da artista no Instagram e TikTok.
- Visitantes que ainda não conhecem o trabalho da artista.

### 4.2 Stakeholders

Artista

Responsável por fornecer informações sobre sua história, trajetória, obras, imagens, descrições e preços, além de atender aos interessados pelo Instagram.

Desenvolvedor

Responsável pelo planejamento, desenvolvimento, implementação e manutenção inicial da plataforma.

Visitantes e possíveis clientes

Pessoas que utilizarão o site para conhecer a artista, visualizar suas produções e entrar em contato por meio das redes sociais.

## 5. Escopo da primeira versão (V1)

### 5.1 Funcionalidades incluídas

A primeira versão deverá contemplar:

- Página inicial: apresentação da artista e do projeto Alma E Arte, com acesso às principais áreas do site.
- Sobre a artista: apresentação de sua história, trajetória, inspirações e relação com a arte.
- Galeria de obras: exposição organizada das produções, incluindo mandalas, aquarelas, pinturas em tela e outras modalidades.
- Informações das obras: apresentação de imagens, títulos quando disponíveis, descrições e preços quando aplicável.
- Contato e encomendas: orientação para que os interessados entrem em contato pelo Instagram, incluindo dúvidas sobre obras e solicitações personalizadas.
- Redes sociais: disponibilização de links para os perfis oficiais do Instagram e TikTok.
- Compra simulada: possibilidade de selecionar uma ou mais obras e confirmar uma compra demonstrativa, com validação pela API, registro temporário em memória e apresentação de uma confirmação ao visitante.
- Responsividade: adaptação da plataforma para computadores, tablets e dispositivos móveis.

### 5.2 Funcionalidades fora do escopo da V1

Não farão parte da primeira versão:
- Pagamentos reais diretamente pelo site ou por serviços externos.
- Processamento de pedidos comerciais, pagamentos reais e gestão de venda ou entrega.
- Cálculo ou integração de frete.
- Cadastro e autenticação de clientes.
- Acompanhamento de pedidos.
- Controle automatizado de estoque.
- Painel administrativo para gerenciamento das obras.

### 5.3 Limites da primeira versão

O visitante poderá conhecer as obras, consultar suas informações, realizar uma compra simulada e acessar as redes sociais da artista.

A compra simulada será limitada ao fluxo demonstrativo previsto na V1. Ela não realizará cobrança, pagamento, reserva comercial, cálculo de frete ou envio da obra. O contato para dúvidas e encomendas personalizadas continuará sendo realizado pelo Instagram, sem sistema próprio de mensagens ou negociação dentro do site.

A inclusão e atualização das informações das obras serão realizadas pelo desenvolvedor durante o desenvolvimento e a manutenção inicial da plataforma. Não haverá painel administrativo ou CRUD para gerenciamento das obras.

### 5.4 Possíveis evoluções futuras

Em versões posteriores, poderão ser considerados:

- Pagamentos diretamente pela plataforma.
- Painel administrativo para a artista cadastrar, editar e remover obras.
- Gerenciamento de pedidos e encomendas.
- Integração com serviços de entrega.
- Recursos adicionais de divulgação e comercialização.

## 6. Jornadas e casos de uso

### 6.1 Jornada principal do visitante
1. O visitante acessa o site diretamente ou por meio de um link divulgado nas redes sociais.
1. Conhece a apresentação da artista e sua proposta.
1. Explora a galeria de obras.
1. Seleciona uma produção para consultar suas informações.
1. Visualiza imagem, descrição e preço, quando disponível.
1. Caso queira experimentar o fluxo de compra, seleciona a opção de compra simulada.
1. Confirma a operação demonstrativa.
1. O sistema envia a solicitação à API, que valida as obras e mantém temporariamente a compra simulada em memória.
1. O visitante recebe uma mensagem de confirmação informando que a operação foi registrada como simulação, sem pagamento real.
1. Caso tenha dúvidas ou queira tratar de uma encomenda personalizada, o visitante poderá acessar o Instagram da artista.
### 6.2 Jornada para encomendas personalizadas
1. O visitante acessa a plataforma.
1. Conhece as produções e as possibilidades de trabalhos personalizados.
1. Identifica a possibilidade de solicitar uma encomenda.
1. Acessa o perfil do Instagram da artista.
1. Entra em contato pelo direct para conversar sobre sua solicitação.
### 6.3 Acesso direto às redes sociais

O visitante também poderá acessar diretamente os perfis oficiais do Instagram e TikTok, sem precisar explorar todas as áreas da plataforma.

### 6.4 Principais casos de uso

- Conhecer a história e a trajetória da artista.
- Visualizar a galeria de obras.
- Consultar informações e preços das produções.
- Realizar e confirmar uma compra simulada de uma ou mais obras.
- Receber a confirmação do registro da compra simulada.
- Demonstrar interesse em uma obra por meio do Instagram.
- Solicitar informações sobre encomendas personalizadas.
- Acessar os perfis da artista nas redes sociais.

## 7. Requisitos funcionais

Os requisitos funcionais descrevem as funcionalidades e ações que a plataforma deverá disponibilizar aos visitantes.

### 7.1 Apresentação da artista

RF01 — Exibir página inicial: o sistema deverá apresentar uma página inicial com informações introdutórias sobre o Alma E Arte e sua proposta artística.

RF02 — Apresentar informações da artista: o sistema deverá disponibilizar uma área com informações sobre a história, trajetória e identidade artística da artista.

### 7.2 Galeria de obras

RF03 — Exibir galeria de artes: o sistema deverá disponibilizar uma galeria com as obras cadastradas para visualização.

RF04 — Exibir informações das obras: o sistema deverá apresentar informações sobre cada obra, incluindo imagem, título quando disponível, descrição e preço quando aplicável.

RF05 — Organizar as obras: o sistema deverá apresentar as produções de maneira organizada, permitindo que os visitantes identifiquem e explorem os trabalhos.

### 7.3 Contato e encomendas

RF06 — Disponibilizar contato pelo Instagram: o sistema deverá oferecer acesso ao perfil oficial da artista no Instagram, permitindo que visitantes entrem em contato pelo direct.

RF07 — Permitir demonstração de interesse: a plataforma deverá orientar os visitantes interessados em uma obra a entrar em contato com a artista pelo Instagram.

RF08 — Divulgar encomendas personalizadas: o sistema deverá apresentar informações sobre a possibilidade de solicitar trabalhos personalizados, direcionando os interessados ao Instagram.

### 7.4 Redes sociais

RF09 — Disponibilizar links das redes sociais: o sistema deverá oferecer acesso aos perfis oficiais da artista no Instagram e TikTok.

### 7.5 Compra simulada

RF10 — Iniciar compra simulada: o sistema deverá permitir que o visitante selecione uma ou mais obras disponíveis na galeria para uma compra simulada.

RF11 — Validar solicitação de compra: a API deverá validar a identificação da obra e os dados necessários para a operação antes de registrar a compra. O valor utilizado deverá corresponder ao valor definido para a obra no lado confiável da aplicação, não devendo ser aceito sem validação apenas por ter sido enviado pelo navegador.

RF12 — Registrar compra simulada: após a validação, a API deverá manter em memória as informações essenciais da compra simulada, incluindo identificador, obras selecionadas, valores considerados, total e status. O registro é temporário e não persiste após o encerramento da API.

RF13 — Apresentar confirmação: após o registro bem-sucedido, o sistema deverá informar ao visitante que a compra simulada foi concluída. Em caso de falha na validação ou no registro, deverá apresentar uma mensagem adequada, sem informar sucesso indevidamente.

### 7.6 Observações

Os requisitos apresentados correspondem ao escopo da primeira versão.

Não será desenvolvido um painel administrativo na V1. A inclusão e atualização das informações das obras serão realizadas pelo desenvolvedor. A compra simulada não exige cadastro ou autenticação de clientes e não envolve pagamento real.

## 8. Requisitos não funcionais

Os requisitos não funcionais estabelecem critérios relacionados à qualidade, usabilidade e funcionamento da plataforma.

RNF01 — Responsividade: o site deverá funcionar adequadamente em celulares, tablets e computadores, adaptando sua apresentação aos diferentes tamanhos de tela.

RNF02 — Desempenho: as páginas deverão apresentar um tempo de carregamento adequado, proporcionando uma boa experiência de navegação.

RNF03 — Legibilidade: os textos deverão apresentar boa leitura, com organização e hierarquia visual que facilitem a compreensão das informações.

RNF04 — Consistência visual: a plataforma deverá manter uma identidade visual consistente em suas diferentes áreas, respeitando a proposta artística do projeto.

RNF05 — Facilidade de manutenção: a estrutura deverá permitir que informações e conteúdos, como imagens e descrições das obras, sejam atualizados pelo desenvolvedor sem dificuldades desnecessárias.

RNF06 — Segurança básica: a plataforma deverá evitar a exposição de informações sensíveis e adotar cuidados básicos de segurança durante seu desenvolvimento.

## 9. Critérios de aceite

Os critérios de aceite estabelecem as condições necessárias para considerar a primeira versão da plataforma funcional e adequada ao que foi proposto.
1. A página de apresentação deverá estar acessível e apresentar claramente a história e a identidade artística da artista.
1. A galeria deverá exibir as obras com imagens, descrições e preços quando disponíveis.
1. O visitante deverá conseguir selecionar uma ou mais obras e confirmar a compra simulada.
1. A API deverá validar a solicitação e manter a compra simulada em memória durante sua execução.
1. Após o registro, o visitante deverá receber uma confirmação que deixe claro que se trata de uma simulação, sem pagamento real.
1. O link do Instagram deverá direcionar corretamente ao perfil oficial da artista, permitindo o contato pelo direct.
1. O site deverá funcionar adequadamente em celulares, tablets e computadores, sem apresentar problemas que prejudiquem a navegação.
1. A navegação deverá ser simples, permitindo que os visitantes encontrem as principais informações da plataforma com facilidade.
1. Os links para os perfis oficiais do Instagram e TikTok deverão funcionar corretamente.
1. A plataforma não deverá realizar pagamentos reais, cobranças ou movimentações financeiras.
1. A primeira versão não deverá incluir painel administrativo, cadastro de clientes ou gerenciamento comercial automatizado de pedidos.
## 10. Dados e integrações

### 10.1 Dados utilizados pela plataforma

A plataforma deverá trabalhar com informações relacionadas à artista e às suas produções.

Informações da artista

- Nome ou identificação artística.
- História e trajetória.
- Apresentação e inspirações.
- Imagens relacionadas ao trabalho artístico.
Informações das obras
- Imagens das produções.
- Título, quando disponível.
- Descrição.
- Preço, quando aplicável.
- Informações complementares necessárias para apresentar cada produção.
Informações das redes sociais
- Endereço do perfil oficial do Instagram.
- Endereço do perfil oficial do TikTok.

### 10.2 Integrações externas

A primeira versão deverá disponibilizar links externos para os perfis oficiais da artista no Instagram e TikTok.

O Instagram será utilizado como canal de contato para dúvidas, demonstração de interesse nas obras e solicitações de encomendas personalizadas.

O TikTok terá finalidade de divulgação e acesso ao conteúdo publicado pela artista.

### 10.3 Compra simulada, pagamentos e transações

A primeira versão contará com uma funcionalidade de compra simulada. A solicitação será enviada pelo front-end Angular à API em ASP.NET Core, que valida as identificações das obras e registra a compra em memória durante a execução da API. O carrinho permite selecionar mais de uma obra.

O registro em memória contém identificador da compra, as obras selecionadas, os valores considerados, o total e o status da compra. Como não há banco de dados, os registros são perdidos quando a API é encerrada ou reiniciada.

A compra é exclusivamente demonstrativa. Não haverá cobrança, processamento de transação financeira, integração com cartão de crédito, gateway ou serviço externo de pagamento, nem movimentação real de dinheiro. A confirmação apresentada ao visitante deverá deixar essa condição explícita.

A V1 terá um carrinho simples com múltiplas obras para demonstração. Não haverá cálculo ou integração de frete, nem acompanhamento comercial de pedidos. O registro da compra simulada não deve ser interpretado como confirmação de venda ou entrega da obra.

### 10.4 Gerenciamento dos dados

As informações e imagens das obras serão inseridas e atualizadas pelo desenvolvedor durante o desenvolvimento e a manutenção inicial.

Não haverá painel administrativo ou ferramenta de gerenciamento disponibilizada à artista na V1.

As informações das obras permanecem previamente definidas no projeto, sem painel administrativo ou CRUD para seu gerenciamento. As compras são guardadas temporariamente em memória pela API, sem SQL Server ou Entity Framework Core. A API é desenvolvida em C# com ASP.NET Core Web API. O detalhamento da estrutura técnica está no TDD.

## 11. Riscos, premissas e dependências

### 11.1 Riscos

Disponibilidade de conteúdo: a falta de imagens, descrições ou informações sobre determinadas obras poderá limitar o conteúdo apresentado na galeria.

Atualização das informações: como a primeira versão não terá painel administrativo, as alterações nas obras dependerão do desenvolvedor, podendo exigir manutenção para atualizar o conteúdo.

Dependência das redes sociais: o contato com a artista dependerá do funcionamento e da disponibilidade do Instagram. Alterações nos perfis ou nas plataformas externas poderão afetar o acesso.

Compatibilidade e responsividade: diferenças entre dispositivos e navegadores poderão ocasionar problemas de apresentação ou navegação, exigindo testes e ajustes.

### 11.2 Premissas

- A artista fornecerá as informações necessárias para sua apresentação e divulgação das obras.
- As imagens e descrições utilizadas no site serão disponibilizadas ou autorizadas pela artista.
- Os preços das obras serão informados pela artista quando aplicável.
- O Instagram e o TikTok da artista estarão disponíveis para divulgação e acesso dos visitantes.
- O contato sobre obras e encomendas será realizado pelo direct do Instagram.
- A primeira versão permitirá somente compras simuladas, sem vendas financeiras efetivas, cobranças ou pagamentos reais.
- Os registros das compras simuladas existem somente durante a execução da API e não precisam ser preservados após seu encerramento nesta versão demonstrativa.
- A inclusão e atualização dos conteúdos serão realizadas pelo desenvolvedor.

### 11.3 Dependências

O desenvolvimento da plataforma dependerá de:
- Disponibilidade das informações sobre a artista.
- Fornecimento das imagens e informações das obras.
- Disponibilidade dos endereços dos perfis oficiais do Instagram e TikTok.
- Definição das tecnologias e da estrutura técnica durante a etapa de planejamento e desenvolvimento.
- Disponibilidade de um ambiente para publicação e acesso à plataforma.

## 12. Questões em aberto e próximos passos

### 12.1 Questões em aberto

Algumas decisões ainda poderão ser definidas durante o planejamento e o desenvolvimento:

- Definição da identidade visual definitiva, incluindo paleta de cores, tipografia e elementos gráficos.
- Definição da organização visual das páginas e da navegação.
- Definição de eventual persistência durável para compras, caso ela se torne necessária em uma versão futura.
- Definição do ambiente de hospedagem e publicação do site.
- Organização e seleção das imagens e informações que serão utilizadas na galeria.
- Definição de possíveis categorias ou formas de organização das obras.
Essas decisões não impedem a continuidade do projeto e poderão ser detalhadas nas próximas etapas da documentação.

### 12.2 Próximos passos

Após a conclusão e revisão do PRD, o desenvolvimento do projeto seguirá as próximas etapas:
1. Revisão do PRD: leitura completa da versão 0.7 para identificar possíveis correções, ajustes ou informações que precisem ser acrescentadas.
1. Elaboração do TDD: documentação técnica do projeto, seguindo as orientações e o modelo apresentados no curso.
1. Elaboração do SDD: documentação da estrutura e do desenho da solução, conforme as orientações do curso.
1. Planejamento do desenvolvimento: definição da arquitetura, das tecnologias e da organização do projeto.
1. Desenvolvimento da plataforma: implementação das funcionalidades previstas no escopo da primeira versão.
1. Testes e validação: verificação do funcionamento das funcionalidades e da experiência de navegação.
1. Publicação: disponibilização da primeira versão da plataforma.
### 12.3 Considerações finais

O PRD estabelece os objetivos, o público, o escopo e os requisitos da primeira versão do Alma E Arte.

O documento servirá como referência para as próximas etapas de planejamento, documentação técnica e desenvolvimento, mantendo o projeto alinhado às necessidades da artista e às funcionalidades definidas para a V1.
