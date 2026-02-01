using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using ProjetoLivrariaTrends.Models;
using System.ComponentModel;
using System.Configuration;

namespace ProjetoLivrariaTrends.DAO
{
    public class AutoresDAO
    {
        SqlCommand ioQuery;
        SqlConnection ioConexao;

        public BindingList<Autores> BuscaAutores(decimal? adcIdautor = null)
        {
            BindingList<Autores> ioListAutores = new BindingList<Autores>();
            using (ioConexao = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                try
                {
                    ioConexao.Open();
                    if (adcIdautor != null)
                    {
                        ioQuery = new SqlCommand("SELECT * FROM AUT_AUTORES WHERE AUT_ID_AUTOR = @idAutor", ioConexao);
                        ioQuery.Parameters.Add(new SqlParameter("@idAutor", adcIdautor));
                    }
                    else
                    {
                        ioQuery = new SqlCommand("SELECT * FROM AUT_AUTORES", ioConexao);
                    }
                    using (SqlDataReader IoReader = ioQuery.ExecuteReader())
                    {
                        while (IoReader.Read())
                        {
                            Autores IoNovoAutor = new Autores(IoReader.GetDecimal(0), IoReader.GetString(1), IoReader.GetString(2), IoReader.GetString(3));
                            ioListAutores.Add(IoNovoAutor);
                        }
                    }
                }
                catch
                {
                    throw new Exception("Erro ao ler autor");
                }
            }
            return ioListAutores;
        }

        public int InsereAutores(Autores aoNovoAutor)
        {
            if (aoNovoAutor == null)
                throw new NullReferenceException();
            int liQtdRegistrosInseridos = 0;
            using (ioConexao = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                try
                {
                    ioConexao.Open();
                    ioQuery = (new SqlCommand("INSERT INTO AUT_AUTORES(AUT_ID_AUTOR, AUT_NM_NOME, AUT_NM_SOBRENOME, AUT_DS_EMAIL) VALUES(@idAutor,@NomeAutor,@sobrenomeAutor,@emailAutor)", ioConexao));
                    ioQuery.Parameters.Add(new SqlParameter("@idAutor", aoNovoAutor.AUT_ID_AUTOR));
                    ioQuery.Parameters.Add(new SqlParameter("@NomeAutor", aoNovoAutor.AUT_NM_NOME));
                    ioQuery.Parameters.Add(new SqlParameter("@sobrenomeAutor", aoNovoAutor.AUT_NM_SOBRENOME));
                    ioQuery.Parameters.Add(new SqlParameter("@emailAutor", aoNovoAutor.AUT_DS_EMAIL));
                    liQtdRegistrosInseridos = ioQuery.ExecuteNonQuery();
                }
                catch(Exception ex)
                {
                    throw new Exception("Erro ao tentar cadastrar Novo Autor");
                }
            }
            return liQtdRegistrosInseridos;
        }

        public int RemoveAutor(Autores aoAutor)
        {
            if (aoAutor == null)
                throw new NullReferenceException();
            int liQtdRegistrosRemovidos = 0;
            using (ioConexao = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                try
                {
                    ioConexao.Open();
                    ioQuery = (new SqlCommand("DELETE FROM AUT_AUTORES WHERE AUT_ID_AUTOR =@idAutor", ioConexao));
                    ioQuery.Parameters.Add(new SqlParameter("@idAutor", aoAutor.AUT_ID_AUTOR));

                    liQtdRegistrosRemovidos = ioQuery.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new Exception("Erro ao tentar cadastrar remover Autor");
                }
            }
            return liQtdRegistrosRemovidos;
        }

        public int AtualizarAutores(Autores aoAutor)
        {
            if (aoAutor == null)
                throw new NullReferenceException();
            int liQtdRegistrosAtulizados = 0;
            using (ioConexao = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                try
                {
                    ioConexao.Open();
                    ioQuery = (new SqlCommand("UPDATE AUT_AUTORES SET AUT_NM_NOME = @NomeAutor, AUT_NM_SOBRENOME = @sobrenomeAutor,AUT_DS_EMAIL = @emailAuto", ioConexao));
                    
                    ioQuery.Parameters.Add(new SqlParameter("@NomeAutor", aoAutor.AUT_NM_NOME));
                    ioQuery.Parameters.Add(new SqlParameter("@sobrenomeAutor", aoAutor.AUT_NM_SOBRENOME));
                    ioQuery.Parameters.Add(new SqlParameter("@emailAutor", aoAutor.AUT_DS_EMAIL));
                    liQtdRegistrosAtulizados = ioQuery.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new Exception("Erro ao tentar atualizar Novo Autor");
                }
            }
            return liQtdRegistrosAtulizados;
        }





    }
}
