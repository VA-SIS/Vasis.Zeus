using ConsoleAppMDFE.Dao;
using ConsoleAppMDFE.Entidades;
using DFe.Classes.Entidades;
using DFe.Classes.Flags;
using DFe.Utils;
using MDFe.Classes.Extensoes;
using MDFe.Classes.Flags;
using MDFe.Classes.Informacoes;
using MDFe.Classes.Informacoes;
using MDFe.Classes.Retorno;
using MDFe.Classes.Servicos.Autorizacao;
using MDFe.Servicos.EventosMDFe;
using MDFe.Utils.Configuracoes;
using Microsoft.Win32;
using NFe.Classes.Informacoes;
using NFe.Classes.Informacoes.Identificacao;
using System.Data.SqlTypes;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using EletronicoMDFe = MDFe.Classes.Informacoes.Teste;
using MDFeEletronico = MDFe.Classes.Informacoes.MDFe;
using VersaoServico = MDFe.Utils.Flags.VersaoServico;

namespace ConsoleAppMDFE
{
    public class MDFeModel
    {
        private string _cnpj;
        public string Cnpj
        {
            get { return _cnpj; }
            set
            {
                _cnpj = value;
                //OnPropertyChanged("Cnpj");
            }
        }
        public void CriarEnviar()
        {
            var config = new ConfiguracaoDao().BuscarConfiguracao();
            CarregarConfiguracoesMDFe(config);
            var mdfe = new MDFeEletronico();
            //var teste = new EletronicoMDFe();
            //teste.Serie = 123;

            #region (ide)
            mdfe.InfMDFe.Ide.CUF = Estado.PR;
            mdfe.InfMDFe.Ide.TpAmb = TipoAmbiente.Homologacao;
            mdfe.InfMDFe.Ide.TpEmit = MDFeTipoEmitente.PrestadorServicoDeTransporte;
            mdfe.InfMDFe.Ide.Mod = ModeloDocumento.MDFe;
            mdfe.InfMDFe.Ide.Serie = 950;
            mdfe.InfMDFe.Ide.NMDF = 11;
            mdfe.InfMDFe.Ide.CMDF = GetRandom();
            mdfe.InfMDFe.Ide.Modal = MDFeModal.Rodoviario;
            mdfe.InfMDFe.Ide.DhEmi = DateTime.Now;
            mdfe.InfMDFe.Ide.TpEmis = MDFeTipoEmissao.Normal;
            mdfe.InfMDFe.Ide.ProcEmi = MDFeIdentificacaoProcessoEmissao.EmissaoComAplicativoContribuinte;
            mdfe.InfMDFe.Ide.VerProc = "versao28383";
            mdfe.InfMDFe.Ide.UFIni = Estado.GO;
            mdfe.InfMDFe.Ide.UFFim = Estado.MT;

            mdfe.InfMDFe.Ide.InfMunCarrega.Add(new MDFeInfMunCarrega
            {
                CMunCarrega = "5211701",
                XMunCarrega = "JANDAIA"
            });

            mdfe.InfMDFe.Ide.InfMunCarrega.Add(new MDFeInfMunCarrega
            {
                CMunCarrega = "5209952",
                XMunCarrega = "INDIARA"
            });

            mdfe.InfMDFe.Ide.InfMunCarrega.Add(new MDFeInfMunCarrega
            {
                CMunCarrega = "5200134",
                XMunCarrega = "ACREUNA"
            });

            //mdfe.InfMDFe.Ide.TpTransp = MDFeTpTransp.CTC;

            #endregion (ide)

            #region teste
            #region dados emitente (emit)
            mdfe.InfMDFe.Emit.CNPJ = config.Empresa.Cnpj;
            mdfe.InfMDFe.Emit.IE = config.Empresa.InscricaoEstadual;
            mdfe.InfMDFe.Emit.XNome = config.Empresa.Nome;
            mdfe.InfMDFe.Emit.XFant = config.Empresa.NomeFantasia;
            mdfe.InfMDFe.Emit.EnderEmit.XLgr = config.Empresa.Logradouro;
            mdfe.InfMDFe.Emit.EnderEmit.Nro = config.Empresa.Numero;
            mdfe.InfMDFe.Emit.EnderEmit.XCpl = config.Empresa.Complemento;
            mdfe.InfMDFe.Emit.EnderEmit.XBairro = config.Empresa.Bairro;
            mdfe.InfMDFe.Emit.EnderEmit.CMun = config.Empresa.CodigoIbgeMunicipio;
            mdfe.InfMDFe.Emit.EnderEmit.XMun = config.Empresa.NomeMunicipio;
            mdfe.InfMDFe.Emit.EnderEmit.CEP = long.Parse(config.Empresa.Cep);
            mdfe.InfMDFe.Emit.EnderEmit.UF = config.Empresa.SiglaUf;
            mdfe.InfMDFe.Emit.EnderEmit.Fone = config.Empresa.Telefone;
            mdfe.InfMDFe.Emit.EnderEmit.Email = config.Empresa.Email;
            #endregion dados emitente (emit)

            #region modal
            if (MDFeConfiguracao.Instancia.VersaoWebService.VersaoLayout == VersaoServico.Versao100)
            {
                mdfe.InfMDFe.InfModal.Modal = new MDFeRodo
                {
                    RNTRC = config.Empresa.RNTRC,
                    VeicTracao = new MDFeVeicTracao
                    {
                        Placa = "KKK9888",
                        RENAVAM = "888888888",
                        UF = Estado.GO,
                        Tara = 222,
                        CapM3 = 222,
                        CapKG = 22,
                        Condutor = new List<MDFeCondutor>
                    {
                        new MDFeCondutor
                        {
                            CPF = "11392381754",
                            XNome = "Ricardão"
                        }
                    },
                        TpRod = MDFeTpRod.Outros,
                        TpCar = MDFeTpCar.NaoAplicavel
                    },

                    VeicReboque = new List<MDFeVeicReboque>
                    {
                        new MDFeVeicReboque
                        {
                            Placa = "LLL7777",
                            RENAVAM = "777777777",
                            UF = Estado.GO,
                            Tara = 111,
                            CapM3 = 111,
                            CapKG = 11,
                            TpCar = MDFeTpCar.NaoAplicavel
                        }
                    },

                };
            }

            if (MDFeConfiguracao.Instancia.VersaoWebService.VersaoLayout == VersaoServico.Versao300)
            {
                //mdfe.InfMDFe.InfModal.Modal = new MDFeRodo();
                //mdfe.InfMDFe.InfModal.ModalRodo = new MDFeRodo 
                //{
                //    InfANTT = new MDFeInfANTT
                //    {
                //        RNTRC = config.Empresa.RNTRC,
                //        InfPag = new List<MDFeInfPag>()
                //        {
                //            new MDFeInfPag
                //            {
                //                CNPJ = Cnpj,
                //                XNome = "Teste",
                //                Comp = new List<MDFeComp>()
                //                {
                //                    new MDFeComp{TpComp = MDFeTpComp.Outros, VComp = 0m, XComp = "Teste"}
                //                },
                //                VContratoProxy = 0m,
                //                InfBanc = new MDFeInfBanc{PIX = "79999999999"}
                //            }
                //        },

                //        // não é obrigatorio
                //        InfCIOT = new List<infCIOT>
                //        {
                //            new infCIOT
                //            {
                //                CIOT = "123456789123",
                //                CNPJ = "21025760000123"
                //            }
                //        }
                //        /*valePed = new MDFeValePed
                //        {
                //            Disp = new List<MDFeDisp>
                //                    {
                //                        new MDFeDisp
                //                        {
                //                            CNPJForn = "21025760000123",
                //                            CNPJPg = "21025760000123",
                //                            NCompra = "838388383",
                //                            vValePed = 100.33m
                //                        }
                //                    }
                //        }*/
                //    },

                //    VeicTracao = new MDFeVeicTracao
                //    {
                //        Placa = "KKK9888",
                //        RENAVAM = "888888888",
                //        UF = Estado.GO,
                //        Tara = 222,
                //        CapM3 = 222,
                //        CapKG = 22,
                //        Condutor = new List<MDFeCondutor>
                //        {
                //            new MDFeCondutor
                //            {
                //                CPF = "11392381754",
                //                XNome = "Ricardão"
                //            }
                //        },
                //        TpRod = MDFeTpRod.Outros,
                //        TpCar = MDFeTpCar.NaoAplicavel
                //    },

                //    LacRodo = new List<MDFeLacre>
                //    {
                //        new MDFeLacre
                //        {
                //            NLacre = "lacre01"
                //        }
                //    }
                //};

                mdfe.InfMDFe.InfModal.Modal = new MDFeRodo
                {
                    InfANTT = new MDFeInfANTT
                    {
                        RNTRC = config.Empresa.RNTRC,
                        InfPag = new List<MDFeInfPag>()
                        {
                            new MDFeInfPag
                            {
                                CNPJ = Cnpj,
                                XNome = "Teste",
                                Comp = new List<MDFeComp>()
                                {
                                    new MDFeComp{TpComp = MDFeTpComp.Outros, VComp = 0m, XComp = "Teste"}
                                },
                                VContratoProxy = 0m,
                                InfBanc = new MDFeInfBanc{PIX = "79999999999"}
                            }
                        },

                        // não é obrigatorio
                        InfCIOT = new List<infCIOT>
                        {
                            new infCIOT
                            {
                                CIOT = "123456789123",
                                CNPJ = "21025760000123"
                            }
                        }
                        /*valePed = new MDFeValePed
                        {
                            Disp = new List<MDFeDisp>
                                    {
                                        new MDFeDisp
                                        {
                                            CNPJForn = "21025760000123",
                                            CNPJPg = "21025760000123",
                                            NCompra = "838388383",
                                            vValePed = 100.33m
                                        }
                                    }
                        }*/
                    },

                    VeicTracao = new MDFeVeicTracao
                    {
                        Placa = "KKK9888",
                        RENAVAM = "888888888",
                        UF = Estado.GO,
                        Tara = 222,
                        CapM3 = 222,
                        CapKG = 22,
                        Condutor = new List<MDFeCondutor>
                        {
                            new MDFeCondutor
                            {
                                CPF = "11392381754",
                                XNome = "Ricardão"
                            }
                        },
                        TpRod = MDFeTpRod.Outros,
                        TpCar = MDFeTpCar.NaoAplicavel
                    },

                    LacRodo = new List<MDFeLacre>
                    {
                        new MDFeLacre
                        {
                            NLacre = "lacre01"
                        }
                    }
                };
            }

            #endregion modal

            #region infMunDescarga
            mdfe.InfMDFe.InfDoc.InfMunDescarga = new List<MDFeInfMunDescarga>
            {
                new MDFeInfMunDescarga
                {
                    XMunDescarga = "CUIABA",
                    CMunDescarga = "5103403",
                    InfCTe = new List<MDFeInfCTe>
                    {
                        new MDFeInfCTe
                        {
                            ChCTe = "35251012345678000195570010000001231876543213"
                        }
                    }
                }
            };


            if (MDFeConfiguracao.Instancia.VersaoWebService.VersaoLayout == VersaoServico.Versao300)
            {
                mdfe.InfMDFe.InfDoc.InfMunDescarga[0].InfCTe[0].Peri = new List<MDFePeri>
                {
                    new MDFePeri
                    {
                        NONU = "1111",
                        QTotProd = "quantidade 20"
                    }
                };
            }

            #endregion infMunDescarga

            #region seg

            if (MDFeConfiguracao.Instancia.VersaoWebService.VersaoLayout == VersaoServico.Versao300)
            {
                mdfe.InfMDFe.Seg = new List<MDFeSeg>();

                mdfe.InfMDFe.Seg.Add(new MDFeSeg
                {
                    InfResp = new MDFeInfResp
                    {
                        CNPJ = "21025760000123",
                        RespSeg = MDFeRespSeg.EmitenteDoMDFe
                    },
                    InfSeg = new MDFeInfSeg
                    {
                        CNPJ = "21025760000123",
                        XSeg = "aaaaaaaaaa"
                    },
                    NApol = "aaaaaaaaaa",
                    NAver = new List<string>
                        {
                            "aaaaaaaa"
                        }
                });
            }

            #endregion

            #region Produto Predominante

            if (MDFeConfiguracao.Instancia.VersaoWebService.VersaoLayout == VersaoServico.Versao300)
            {
                mdfe.InfMDFe.ProdPred = new MDFeProdPred
                {
                    TpCarga = MDFeTpCarga.CargaGeral,
                    XProd = "aaaaaaaaaaaaaaaaaaaaa",
                    InfLotacao = new MDFeInfLotacao
                    {
                        InfLocalCarrega = new MDFeInfLocalCarrega
                        {
                            CEP = "75950000"
                        },
                        InfLocalDescarrega = new MDFeInfLocalDescarrega
                        {
                            CEP = "75950000"
                        }
                    },
                    Ncm = "01069000"
                };
            }

            #endregion

            #region Totais (tot)
            mdfe.InfMDFe.Tot.QCTe = 1;
            mdfe.InfMDFe.Tot.vCarga = 500.00m;
            mdfe.InfMDFe.Tot.CUnid = MDFeCUnid.KG;
            mdfe.InfMDFe.Tot.QCarga = 100.0000m;
            #endregion Totais (tot)

            #region informações adicionais (infAdic)
            mdfe.InfMDFe.InfAdic = new MDFeInfAdic
            {
                InfCpl = "aaaaaaaaaaaaaaaa"
            };
            #endregion

            #region dados responsavel tecnico 

            mdfe.InfMDFe.InfRespTec = new MDFeInfRespTec
            {
                CNPJ = "21025760000123",
                Email = "robertoalvespereira18@gmail.com",
                Fone = "64981081602",
                XContato = "roberto alves",
                HashCSRT = "",
                ProxyIdCSRT = "0"
            };

            #endregion
            #endregion

            //mdfe.SalvarXmlEmDisco();

            //teste para recuperar xml salvo e transmitir
            //mdfe = CarregarXmlSalvo(mdfe);

            //var mdfe3 = XmlSerializer. Deserialize<MDFeEletronico>("xmlString");
            //var json2 = JsonSerializer.Serialize(mdfe);


            //var options = new JsonSerializerOptions
            //{
            //    WriteIndented = true,
            //    ReferenceHandler = ReferenceHandler.Preserve
            //};  

            //// Crie uma instância de JsonSerializerOptions
            //var options = new JsonSerializerOptions
            //{
            //    WriteIndented = true,
            //    IncludeFields = true, // Habilita a serialização de campos
            //    PropertyNameCaseInsensitive = false
            //};

            //*codigo ok para serializar e desserializar MDFe para JSON usando System.Text.Json
             
            string json = MdfeJsonHelper.SerializarParaJson(mdfe);
            //string jsonRead = File.ReadAllText("mdfe.json");//ler arquivo path
            Console.WriteLine(json);
            var mDFE = MdfeJsonHelper.DesserializarDeJson(json);            
            MDFe.Classes.Informacoes.MDFe mdfeClasse = MdfeJsonHelper.DesserializarDeJson(json);
            
            //*/

            ////serializar
            //string jsonString = JsonSerializer.Serialize(teste, options);
            //Teste mdfeDesserializado = JsonSerializer.Deserialize<Teste>(jsonString, options)!;

            //string jsonString2 = JsonSerializer.Serialize(mdfe.InfMDFe.Ide, options);
            //MDFe.Classes.Informacoes.MDFe mdfeDesserializado2 = JsonSerializer.Deserialize<MDFe.Classes.Informacoes.MDFe>(jsonString2, options)!;

            //string jsonString3 = JsonSerializer.Serialize(mdfe, options);
            //Console.WriteLine(jsonString3);
            //MDFeEletronico mdfeDesserializado3 = JsonSerializer.Deserialize<MDFeEletronico>(jsonString3)!;

            //using System.Xml.Serialization;
            //using System.IO;

            //// Supondo que 'xmlString' contém o conteúdo do seu arquivo XML
            //string xmlString = "<MinhaClasse><Nome>Exemplo</Nome><Idade>30</Idade></MinhaClasse>";
            //XmlSerializer serializer = new XmlSerializer(typeof(MinhaClasse));
            //StringReader reader = new StringReader(xmlString);
            //MinhaClasse objeto = (MinhaClasse)serializer.Deserialize(reader);
            ////https://www.google.com/search?q=como+converter+xml+para+json+c%23+usando+netcore&oq=como+converter+xml+para+json+c%23+usando+netcore&gs_lcrp=EgZjaHJvbWUyBggAEEUYOdIBCTEyODgxajBqN6gCCLACAQ&sourceid=chrome&ie=UTF-8
        }

        private static int GetRandom()
        {
            var rand = new Random();
            return rand.Next(11111111, 99999999);
        }

        private static void CarregarConfiguracoesMDFe(Configuracao config)
        {
            //var configuracaoCertificado = new ConfiguracaoCertificado
            //{
            //    TipoCertificado = TipoCertificado.A1Repositorio,
            //    Serial = config.CertificadoDigital.NumeroDeSerie,
            //    Senha = config.CertificadoDigital.Senha,
            //    //Arquivo = config.CertificadoDigital.CaminhoArquivo,
            //    ManterDadosEmCache = config.CertificadoDigital.ManterEmCache,
            //};

            //MDFeConfiguracao.Instancia.ConfiguracaoCertificado = configuracaoCertificado;
            //MDFeConfiguracao.Instancia.CaminhoSchemas = config.ConfigWebService.CaminhoSchemas;
            MDFeConfiguracao.Instancia.CaminhoSalvarXml = config.DiretorioSalvarXml;
            MDFeConfiguracao.Instancia.IsSalvarXml = config.IsSalvarXml;

            MDFeConfiguracao.Instancia.VersaoWebService.VersaoLayout = config.ConfigWebService.VersaoLayout;

            MDFeConfiguracao.Instancia.VersaoWebService.TipoAmbiente = config.ConfigWebService.Ambiente;
            MDFeConfiguracao.Instancia.VersaoWebService.UfEmitente = config.ConfigWebService.UfEmitente;
            MDFeConfiguracao.Instancia.VersaoWebService.TimeOut = config.ConfigWebService.TimeOut;
            MDFeConfiguracao.Instancia.IsAdicionaQrCode = true;
        }

        public MDFeEletronico CarregarXmlSalvo(MDFeEletronico mdfe)
        {
            var config = new ConfiguracaoDao().BuscarConfiguracao();
            CarregarConfiguracoesMDFe(config);

            var evento = new ServicoMDFeEvento();

            //MDFeEletronico mdfe;
            var caminhoXml = BuscarArquivoXmlMDFe();

            try
            {
                var enviMDFe = MDFeEnviMDFe.LoadXmlArquivo(caminhoXml);

                mdfe = enviMDFe.MDFe;
            }
            catch
            {
                try
                {
                    mdfe = MDFeEletronico.LoadXmlArquivo(caminhoXml);
                }
                catch
                {
                    var proc = FuncoesXml.ArquivoXmlParaClasse<MDFeProcMDFe>(caminhoXml);
                    mdfe = proc.MDFe;
                }
            }
            return mdfe;
        }

        public string BuscarArquivoXmlMDFe()
        {
            //var janelaArquivo = new OpenFileDialog
            //{
            //    Filter = "XML(*.xml)|*.xml"
            //};

            //if (janelaArquivo.ShowDialog() == true)
            //{
            //    var caminhoXml = janelaArquivo.FileName;

            //    if (caminhoXml == null) return string.Empty;

            //    return caminhoXml;
            //}
            return "C:\\xml-salvar\\41251114637269000198587500000000011392886875-mdfe.xml";
        }
    }

    public static class MdfeJsonHelper
    {
        public static string SerializarParaJson(MDFe.Classes.Informacoes.MDFe mdfe)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true // deixa o JSON bonito
            };

            return JsonSerializer.Serialize(mdfe, options);
        }

        public static MDFeEletronico DesserializarDeJson(string json)
        {
            // Crie uma instância de JsonSerializerOptions
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                IncludeFields = true, // Habilita a serialização de campos
                PropertyNameCaseInsensitive = false
            };
            return JsonSerializer.Deserialize<MDFeEletronico>(json, options);
        }        
    }
}


//using System;

//possibilidade de usar NewtonSoft.Json esta classe segundo gpt ja faz isso diretamente
//optei por System.Text.Json por ser nativo do .net core


//tirar abstract
//namespace MDFe.Classes.Contratos
//{
//    [Serializable]
//    public class MDFeModalContainer
//    {

//    }
//}



//alterar aqui de Private para public para serializar no json- netcore
//[Serializable]
//public class MDFeIde 
//{

//    public MDFeIde()
//    {
//        InfMunCarrega = new List<MDFeInfMunCarrega>();
//        InfPercurso = new List<MDFeInfPercurso>();
//    }