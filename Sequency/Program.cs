using Sequency.Models;
using Sequency.Utilities;

class Program
{
    static void Main()
    {
        var results = new HashSet<string>();

        string[] paths = [
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\AnexaArquivoBenner",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\Aplicativo São Cristóvão",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\APS",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\ARVO",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\AtualizacaoCadastral",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\Automation",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\AutomatizarAnexoBenner",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\BI Monitor Outros Serviços",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\BKPS OBJETOS LOAD",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\boletoarearestritafuncionarios",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\CAIS",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\Códigos Python",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\Conecta São Cristóvão",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\CriarAssinaturaCorporativa",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\Cubo Tecnologia",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\DRGCapturaDadosICSAP",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\DrMobileAPIAvisoCancelamento",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\ECGNow_IntegracaoMVSOUL",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\FormularioOuvidoriaInstagram",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\FormulariosAutomatizados",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\GestaodeRevistasDigitais",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\GestaoEntrevistaQualificada",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\GitHub Keys",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\GLPI 160093 - FASE 1 - MELHORIA PS",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\GLPI 160100 - AUTOMAÇÃO DE EXCLUSÃO DE EXAMES NÃO LAUDADOS NO REPASSE MÉDICO",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\GLPI 160101- FASE 3 - MELHORIA PS",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\GLPI 162522 - AUTORIZACAO PRESCRICOES ONCOLOGICAS",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\GLPI 162772 - EXTRAIR REGRAS DE NEGÓCIO",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\GLPI 165384 - TELEMEDICINA PRE ANESTESICO",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\GLPI 194573 - SOLICITAÇÃO DE REMOÇÃO",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\GLPI 218670 - PAINEL DE MEDICACOES",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\GLPI 223519 - REPASSE CAIS",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\GLPI 232073 - REFORMULAÇÃO PAINEL NUCLEO CIRURGICO",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\GLPI's 220184 e 220185 - CONTAS AMB E PS (EVASÃO)",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\Grupo DOC",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\HTML",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\imagens_boletim",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\KitBoasVindasValid",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\Mãe Coruja",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\Marlin",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\MVWebCSharp - SCMA",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\OBJETOS AGENDAMENTO MEDICO",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\OBJETOS FATURAMENTO",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\OBJETOS PORTAL MEDICO",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\Omini",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\Outubro Rosa",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\PaineIndicadoresExternos",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\PaineisFarmaciaCentral",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\PAINEL DE GESTAO DE LEITOS",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\PainelCirurgiasRegulacao",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\para analise",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\PDFcompressor",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\Portal do Beneficiario",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\Portal Serviços Benner",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\PortalCorretor",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\QuestionarioAPS",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\Reconhecimento Facial",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\Regulação",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\Repasse",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\Robô Instagram_GLPI 181723",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\Robo_Faturamento_Visitas",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\Robo_Faturamento_Visitas_old",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\SCAI",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\TabRotate Código",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\Telemedicina",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\TODO_LIST",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\Totem - New React",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\TratarRetornoEmail - GLPI 165257",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\URA- UNIFICADA",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\WebAppRedeCredenciada_CORS",
            @"G:\TI - Desenvolvimento e BI\Desenvolvimento\webhook"
        ];

        string[] directories = Dir.All(paths, new DirModel
        {
            Ignore = [
                ".vs",
                ".git",
                ".github",
                "obj",
                "bin",
                "node_modules",
                "css",
                "js"
            ]
        });
        var dirProgress = new Progress("Directories scan progress:", directories.Length);

        foreach (string dir in directories)
        {
            string? id = "";
            string? val = "";
            dirProgress.Update();

            string[] files =  Archive.All(dir, new FilesModel
            {
                Extension = ".cs",
            });

            foreach (string file in files)
            {
                var lines = Reader.Lines(file);

                foreach (string line in lines)
                {
                    var sid = Reader.Search(line, @"SID\s*=\s*(.*?)\s*Pcorp01");
                    var nextval = Reader.Search(line, @"SAUDEPRO.\s*(.*?)\s*.NEXTVAL");

                    if (sid.found)
                    {
                        var checkid = Reader.Search(line, @"\bid\s*=\s*([^;]+)");

                        if (checkid.found)
                            id = checkid.between;
                    }

                    if (nextval.found)
                        val = nextval.between;
                    
                }
            }

            if(!String.IsNullOrEmpty(id) && !String.IsNullOrEmpty(val))
            {
                results.Add($"GRANT SELECT {val} TO {id};");
            }
        }

        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string projectRoot = Path.Combine(AppContext.BaseDirectory, "..", "..", "..");
        projectRoot = Path.GetFullPath(projectRoot);

        string docsFolder = Path.Combine(projectRoot, "docs");

        if (!Directory.Exists(docsFolder))
            Directory.CreateDirectory(docsFolder);

        string outputFile = Path.Combine(docsFolder, $"results_{timestamp}.txt");

        File.WriteAllLines(outputFile, results);

        Writer.Clean($"Finished scan. Results saved in: {outputFile}");
    }
}