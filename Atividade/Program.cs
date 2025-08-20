using system;
namespace Atividade
{
class program
    {
     static void main(string[] args)
      {
        float val_pag;
                        console.whiteline("informar nome");
                        string var_nome = console.readline();
                        console.writeline("informar endereço");
                        string var_endereco = console.readline();
                        console.writeline("pessoa fisica (f) ou pessoa juridica(j)?");
                        string var_tipo = console.readline();
                        if(var_tipo == "f")
                        {
                            // ---- pessoa fisica ----
                            pessoa_fisica pf = new pessoa_fisca();
                            pf.nome = var_nome ;
                            pf.endereco = var_endereco;
                            console.writeline("informar cpf:");
                            pf.cpf = console.readline();
                            console.writeline("informar rg:");
                            pf.rg = console.readline();
                            console.writeline("informar valor de compra:");
                            val.pag = float.parse(console.readline());
                            pf.pagar_imposto(val_pag);
                            console.writeline("-------- Pessoa Fisica --------");

                            console.writeline("nome ...............: " + pf.nome);
                            console.writeline("endereço............: " + pf.endereco);
                            console.writeline("cpf.................: " + pf.cpf);
                            console.writeline("rg..................: " + pf.rg);
                            console.writeline("valor de compra.....: " + pf.valor.tostring("C"));
                            console.writeline("Imposto.............: " + pf.valor_imposto.tostring("C"));
                            console.writeline("total a pagar.......: " + pf.total.tostring("C"));
                        }
                        if(var_tipo == "j")
                        }

                         // ---- pessoa juridica ----
                            pessoa_juridica pj = new pessoa_juridica();
                            pj.nome = var_nome ;
                            pf.endereco = var_endereco;
                            console.writeline("informar CNPJ:");
                            pj.cpf = console.readline();
                            console.writeline("informar IE :");
                            pj.rg = console.readline();
                            console.writeline("informar valor de compra:");
                            val.pag = float.parse(console.readline());
                            pj.pagar_imposto(val_pag);
                            console.writeline("-------- Pessoa Juridica --------");

                            console.writeline("nome ...............: " + pj.nome);
                            console.writeline("endereço............: " + pj.endereco);
                            console.writeline("cnpj................: " + pj.cnpj);
                            console.writeline("ie..................: " + pj.ie);
                            console.writeline("valor de compra.....: " + pj.valor.tostring("C"));
                            console.writeline("Imposto.............: " + pj.valor_imposto.tostring("C"));
                            console.writeline("total a pagar.......: " + pj.total.tostring("C"));

            }
        }              
        
    }
}