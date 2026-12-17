// =========================================================================
// CAMPUSLAB - PROTÓTIPO STANDALONE (TP1)
// Trilha: C# (.NET 10) | Paradigma: Estruturado (Sem Orientação a Objetos)
// =========================================================================

// 1:
// DADOS DO SOLICITANTE (Variáveis primitivas simulando um usuário logado)
string matriculaSolicitante = "2026001";
string nomeSolicitante = "Ana Souza";
bool usuarioAtivo = true;
int operacoesSimultaneasUsuario = 0; // máximo de operações permitido = 2
bool possuiDevolucaoAtrasada = false; // bloqueia novos pedidos

// 2:
// DADOS DOS EQUIPAMENTOS (Simulando 2 unidades físicas distintas - RN01)
// Status possíveis:
// 1 = Disponível, 2 = Reservado, 3 = Emprestado, 4 = Em Manutenção
int patrimonio1 = 1001;
string nomeEquip1 = "Notebook Dell Latitude 5440";
string categoriaEquip1 = "Informática";
int statusEquip1 = 1; // Inicia Disponível

int patrimonio2 = 1002;
string nomeEquip2 = "Projetor Epson PowerLite";
string categoriaEquip2 = "Audiovisual";
int statusEquip2 = 1; // Inicia Disponível

// 3:
// CONTROLE DO EMPRÉSTIMO ATIVO (Para cálculo de prazo de 7 dias - RN05)
int patrimonioEmprestimoAtual = 0;
DateTime dataRetirada = DateTime.MinValue;
DateTime dataPrevistaDevolucao = DateTime.MinValue;

// 4:
// CONTROLE DE PERFIL DE ACESSO (RNF04)
// 0 = Tela de seleção | 1 = Solicitante | 2 = Responsável pelo Laboratório
int perfilAtual = 0;
bool executando = true;

while (executando)
{
    // --- TELA INICIAL: ESCOLHA DE PERFIL ---
    if (perfilAtual == 0)
    {
        Console.WriteLine("\n==============================================");
        Console.WriteLine("       CAMPUSLAB - CONTROLE DE LABORATÓRIO    ");
        Console.WriteLine("==============================================");
        Console.WriteLine("1 - Entrar como Solicitante (Aluno/Professor)");
        Console.WriteLine("2 - Entrar como Responsável pelo Laboratório");
        Console.WriteLine("0 - Sair do sistema");
        Console.Write("Escolha uma opção: ");

        if (!int.TryParse(Console.ReadLine(), out int escolhaPerfil))
        {
            Console.WriteLine("Opção inválida! Digite 0, 1 ou 2.");
            continue;
        }

        if (escolhaPerfil == 0)
        {
            executando = false;
            Console.WriteLine("\nEncerrando o protótipo CampusLab...");
        }
        else if (escolhaPerfil == 1 || escolhaPerfil == 2)
        {
            perfilAtual = escolhaPerfil;
        }
        else
        {
            Console.WriteLine("Perfil inexistente! Digite 0, 1 ou 2.");
        }
        continue;
    }

    // --- MENU DO SOLICITANTE (PERFIL 1) ---
    if (perfilAtual == 1)
    {
        Console.WriteLine("\n==============================================");
        Console.WriteLine($"  MENU SOLICITANTE: {nomeSolicitante} ({matriculaSolicitante})");
        Console.WriteLine($"  Ativo: {(usuarioAtivo ? "Sim" : "Não")} | Operações: {operacoesSimultaneasUsuario}/2 | Atrasos: {(possuiDevolucaoAtrasada ? "SIM" : "Não")}");
        Console.WriteLine("==============================================");
        Console.WriteLine("1 - Consultar Equipamentos (UC01)");
        Console.WriteLine("2 - Solicitar Empréstimo (UC02)");
        Console.WriteLine("3 - Cancelar Solicitação Pendente (UC03)");
        Console.WriteLine("9 - Trocar de Perfil");
        Console.Write("Escolha uma opção: ");

        if (!int.TryParse(Console.ReadLine(), out int opcaoSol))
        {
            Console.WriteLine("Opção inválida! Digite um número válido.");
            continue;
        }

        switch (opcaoSol)
        {
            case 1: // UC01:
                    // CONSULTAR EQUIPAMENTOS
                Console.WriteLine("\n--- INVENTÁRIO DO LABORATÓRIO ---");
                string textoStatus1 = statusEquip1 == 1 ? "Disponível" :
                                      statusEquip1 == 2 ? "Reservado" :
                                      statusEquip1 == 3 ? "Emprestado" : "Em Manutenção";

                string textoStatus2 = statusEquip2 == 1 ? "Disponível" :
                                      statusEquip2 == 2 ? "Reservado" :
                                      statusEquip2 == 3 ? "Emprestado" : "Em Manutenção";

                Console.WriteLine($"[{patrimonio1}] {nomeEquip1} ({categoriaEquip1}) -> Status: {textoStatus1}");
                Console.WriteLine($"[{patrimonio2}] {nomeEquip2} ({categoriaEquip2}) -> Status: {textoStatus2}");
                break;

            case 2: // UC02:
                    // SOLICITAR EMPRÉSTIMO
                Console.Write("\nInforme o código de patrimônio desejado (1001 ou 1002): ");
                int.TryParse(Console.ReadLine(), out int patSolicitado);

                // Validações das Regras de Negócio (RN02 e RN03)
                if (!usuarioAtivo)
                {
                    Console.WriteLine("BLOQUEADO: Usuário com cadastro inativo não pode solicitar equipamentos.");
                }
                else if (possuiDevolucaoAtrasada)
                {
                    Console.WriteLine("BLOQUEADO: Usuário possui devolução em atraso.");
                }
                else if (operacoesSimultaneasUsuario >= 2)
                {
                    Console.WriteLine("BLOQUEADO: Limite máximo de 2 operações simultâneas atingido.");
                }
                else if (patSolicitado == patrimonio1)
                {
                    if (statusEquip1 == 1)
                    {
                        statusEquip1 = 2; // Muda para Reservado
                        operacoesSimultaneasUsuario++;
                        Console.WriteLine($"SUCESSO: Solicitação registrada para '{nomeEquip1}'. Status agora é RESERVADO (Aguardando Análise).");
                    }
                    else
                    {
                        Console.WriteLine("BLOQUEADO: Este equipamento não está disponível no momento.");
                    }
                }
                else if (patSolicitado == patrimonio2)
                {
                    if (statusEquip2 == 1)
                    {
                        statusEquip2 = 2; // Muda para Reservado
                        operacoesSimultaneasUsuario++;
                        Console.WriteLine($"SUCESSO: Solicitação registrada para '{nomeEquip2}'. Status agora é RESERVADO (Aguardando Análise).");
                    }
                    else
                    {
                        Console.WriteLine("BLOQUEADO: Este equipamento não está disponível no momento.");
                    }
                }
                else
                {
                    Console.WriteLine("ERRO: Código de patrimônio não encontrado.");
                }
                break;

            case 3: // UC03:
                    // CANCELAR SOLICITAÇÃO PENDENTE
                Console.Write("\nInforme o patrimônio da solicitação a cancelar (1001 ou 1002): ");
                int.TryParse(Console.ReadLine(), out int patCancelar);

                // Regra RN06:
                // Só pode cancelar se estiver Reservado (Aguardando Análise)
                if (patCancelar == patrimonio1 && statusEquip1 == 2)
                {
                    statusEquip1 = 1; // Retorna para Disponível
                    operacoesSimultaneasUsuario--;
                    Console.WriteLine("SUCESSO: Solicitação cancelada pelo solicitante. Equipamento 1001 voltou a ficar DISPONÍVEL.");
                }
                else if (patCancelar == patrimonio2 && statusEquip2 == 2)
                {
                    statusEquip2 = 1;
                    operacoesSimultaneasUsuario--;
                    Console.WriteLine("SUCESSO: Solicitação cancelada pelo solicitante. Equipamento 1002 voltou a ficar DISPONÍVEL.");
                }
                else
                {
                    Console.WriteLine("BLOQUEADO: Não há solicitação aguardando análise para este item (se já foi retirado, faça a devolução).");
                }
                break;

            case 9:
                perfilAtual = 0; // Volta para a seleção de perfil
                break;

            default:
                Console.WriteLine("Opção inexistente ou não permitida para o perfil Solicitante.");
                break;
        }
    }
    // --- MENU DO RESPONSÁVEL PELO LABORATÓRIO (PERFIL 2) ---
    else if (perfilAtual == 2)
    {
        Console.WriteLine("\n==============================================");
        Console.WriteLine("     MENU RESPONSÁVEL PELO LABORATÓRIO        ");
        Console.WriteLine("==============================================");
        Console.WriteLine("1 - Consultar Equipamentos (UC01)");
        Console.WriteLine("2 - Aprovar e Confirmar Retirada (UC05)");
        Console.WriteLine("3 - Registrar Devolução (UC06)");
        Console.WriteLine("4 - Alternar Manutenção de Equipamento (UC07)");
        Console.WriteLine("9 - Trocar de Perfil");
        Console.Write("Escolha uma opção: ");

        if (!int.TryParse(Console.ReadLine(), out int opcaoResp))
        {
            Console.WriteLine("Opção inválida! Digite um número válido.");
            continue;
        }

        switch (opcaoResp)
        {
            case 1: // UC01:
                    // CONSULTAR EQUIPAMENTOS
                Console.WriteLine("\n--- INVENTÁRIO DO LABORATÓRIO ---");
                string textoStatus1 = statusEquip1 == 1 ? "Disponível" :
                                      statusEquip1 == 2 ? "Reservado" :
                                      statusEquip1 == 3 ? "Emprestado" : "Em Manutenção";

                string textoStatus2 = statusEquip2 == 1 ? "Disponível" :
                                      statusEquip2 == 2 ? "Reservado" :
                                      statusEquip2 == 3 ? "Emprestado" : "Em Manutenção";

                Console.WriteLine($"[{patrimonio1}] {nomeEquip1} ({categoriaEquip1}) -> Status: {textoStatus1}");
                Console.WriteLine($"[{patrimonio2}] {nomeEquip2} ({categoriaEquip2}) -> Status: {textoStatus2}");
                break;

            case 2: // UC05:
                    // ANALISAR SOLICITAÇÃO E REGISTRAR RETIRADA
                Console.Write("\nInforme o patrimônio reservado para confirmar retirada (1001 ou 1002): ");
                int.TryParse(Console.ReadLine(), out int patRetirada);

                if (patRetirada == patrimonio1 && statusEquip1 == 2)
                {
                    statusEquip1 = 3; // Muda para Emprestado
                    patrimonioEmprestimoAtual = patrimonio1;
                    dataRetirada = DateTime.Now;
                    dataPrevistaDevolucao = dataRetirada.AddDays(7); // Regra RN05: 7 dias corridos
                    Console.WriteLine("SUCESSO: Retirada confirmada! Empréstimo ATIVO.");
                    Console.WriteLine($"Data Retirada: {dataRetirada:dd/MM/yyyy} | Prazo Devolução: {dataPrevistaDevolucao:dd/MM/yyyy}");
                }
                else if (patRetirada == patrimonio2 && statusEquip2 == 2)
                {
                    statusEquip2 = 3; // Muda para Emprestado
                    patrimonioEmprestimoAtual = patrimonio2;
                    dataRetirada = DateTime.Now;
                    dataPrevistaDevolucao = dataRetirada.AddDays(7);
                    Console.WriteLine("SUCESSO: Retirada confirmada! Empréstimo ATIVO.");
                    Console.WriteLine($"Data Retirada: {dataRetirada:dd/MM/yyyy} | Prazo Devolução: {dataPrevistaDevolucao:dd/MM/yyyy}");
                }
                else
                {
                    Console.WriteLine("BLOQUEADO: Este equipamento não possui solicitação reservada aguardando retirada.");
                }
                break;

            case 3: // UC06:
                    // REGISTRAR DEVOLUÇÃO
                Console.Write("\nInforme o patrimônio do equipamento devolvido (1001 ou 1002): ");
                int.TryParse(Console.ReadLine(), out int patDevolucao);

                // Regra RN08:
                // Só permite devolução se o status for Emprestado (3)
                if (patDevolucao == patrimonio1 && statusEquip1 == 3)
                {
                    statusEquip1 = 1; // Retorna para Disponível
                    operacoesSimultaneasUsuario--;
                    possuiDevolucaoAtrasada = false;
                    Console.WriteLine($"SUCESSO: Devolução registrada em {DateTime.Now:dd/MM/yyyy}. Empréstimo FINALIZADO e item DISPONÍVEL.");
                }
                else if (patDevolucao == patrimonio2 && statusEquip2 == 3)
                {
                    statusEquip2 = 1;
                    operacoesSimultaneasUsuario--;
                    possuiDevolucaoAtrasada = false;
                    Console.WriteLine($"SUCESSO: Devolução registrada em {DateTime.Now:dd/MM/yyyy}. Empréstimo FINALIZADO e item DISPONÍVEL.");
                }
                else
                {
                    Console.WriteLine("BLOQUEADO: Devolução inválida. O equipamento não está atualmente emprestado.");
                }
                break;

            case 4: // UC07:
                    // GERENCIAR MANUTENÇÃO
                Console.Write("\nInforme o patrimônio para alternar manutenção (1001 ou 1002): ");
                int.TryParse(Console.ReadLine(), out int patManut);

                // Regra RN07:
                // Apenas equipamentos Disponíveis (1) vão para Manutenção (4)
                if (patManut == patrimonio1)
                {
                    if (statusEquip1 == 1)
                    {
                        statusEquip1 = 4;
                        Console.WriteLine("SUCESSO: Equipamento 1001 encaminhado para MANUTENÇÃO.");
                    }
                    else if (statusEquip1 == 4)
                    {
                        statusEquip1 = 1;
                        Console.WriteLine("SUCESSO: Manutenção concluída. Equipamento 1001 retornou para DISPONÍVEL.");
                    }
                    else
                    {
                        Console.WriteLine("BLOQUEADO: Equipamento reservado ou emprestado não pode ir para manutenção.");
                    }
                }
                else if (patManut == patrimonio2)
                {
                    if (statusEquip2 == 1)
                    {
                        statusEquip2 = 4;
                        Console.WriteLine("SUCESSO: Equipamento 1002 encaminhado para MANUTENÇÃO.");
                    }
                    else if (statusEquip2 == 4)
                    {
                        statusEquip2 = 1;
                        Console.WriteLine("SUCESSO: Manutenção concluída. Equipamento 1002 retornou para DISPONÍVEL.");
                    }
                    else
                    {
                        Console.WriteLine("BLOQUEADO: Equipamento reservado ou emprestado não pode ir para manutenção.");
                    }
                }
                else
                {
                    Console.WriteLine("ERRO: Código de patrimônio inválido.");
                }
                break;

            case 9:
                perfilAtual = 0; // Volta para a seleção de perfil
                break;

            default:
                Console.WriteLine("Opção inexistente ou não permitida para o perfil Responsável.");
                break;
        }
    }
}