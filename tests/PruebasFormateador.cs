using TSqlFormatter.Core;
using Xunit;

namespace TSqlFormatter.Tests
{
    public class PruebasFormateador
    {
        #region Pruebas básicas

        [Fact]
        public void Formatear_SelectSimple_DevuelveSqlFormateado()
        {
            // Preparar
            var formateador = new Formateador();
            var entrada = "select id, name from users";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            Assert.NotNull(resultado);
            Assert.Contains("SELECT", resultado);
            Assert.Contains("FROM", resultado);
        }

        [Fact]
        public void Formatear_SqlInvalido_DevuelveOriginal()
        {
            // Preparar
            var formateador = new Formateador();
            var entrada = "select from where";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            Assert.Equal(entrada, resultado);
        }

        [Fact]
        public void Formatear_CadenaVacia_DevuelveVacia()
        {
            // Preparar
            var formateador = new Formateador();

            // Actuar
            var resultado = formateador.Formatear("");

            // Verificar
            Assert.Equal("", resultado);
        }

        [Fact]
        public void Formatear_CadenaNula_DevuelveNula()
        {
            // Preparar
            var formateador = new Formateador();

            // Actuar
            var resultado = formateador.Formatear(null!);

            // Verificar
            Assert.Null(resultado);
        }

        #endregion

        #region Pruebas de formato de palabras clave

        [Fact]
        public void Formatear_ConPalabrasClaveMayusculas_FormateaCorrectamente()
        {
            // Preparar
            var configuracion = new ConfiguracionFormateador { FormatoPalabrasClave = FormatoPalabrasClave.Mayusculas };
            var formateador = new Formateador(configuracion);
            var entrada = "select id from users where id = 1";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            Assert.Contains("SELECT", resultado);
            Assert.Contains("FROM", resultado);
            Assert.Contains("WHERE", resultado);
        }

        [Fact]
        public void Formatear_ConPalabrasClaveMinusculas_FormateaCorrectamente()
        {
            // Preparar
            var configuracion = new ConfiguracionFormateador { FormatoPalabrasClave = FormatoPalabrasClave.Minusculas };
            var formateador = new Formateador(configuracion);
            var entrada = "SELECT id FROM users WHERE id = 1";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            Assert.Contains("select", resultado);
            Assert.Contains("from", resultado);
            Assert.Contains("where", resultado);
        }

        #endregion

        #region Pruebas de posición de comas

        [Fact]
        public void Formatear_ConComaAntesDeColumna_FormateaCorrectamente()
        {
            // Preparar
            var configuracion = new ConfiguracionFormateador { PosicionComa = PosicionComa.AntesDeColumna };
            var formateador = new Formateador(configuracion);
            var entrada = "select id, name, email from users";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            Assert.Contains(", name", resultado);
            Assert.Contains(", email", resultado);
        }

        #endregion

        #region Pruebas de espaciado de operadores

        [Fact]
        public void Formatear_ConEspacioAlrededorOperadores_FormateaCorrectamente()
        {
            // Preparar
            var configuracion = new ConfiguracionFormateador { EspacioAlrededorOperadores = true };
            var formateador = new Formateador(configuracion);
            var entrada = "select * from users where id=1";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            Assert.Contains("= 1", resultado);
        }

        [Fact]
        public void Formatear_SinEspacioAlrededorOperadores_FormateaCorrectamente()
        {
            // Preparar
            var configuracion = new ConfiguracionFormateador { EspacioAlrededorOperadores = false };
            var formateador = new Formateador(configuracion);
            var entrada = "select * from users where id = 1";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            Assert.Contains("=1", resultado);
        }

        #endregion

        #region Pruebas de palabra clave AS

        [Fact]
        public void Formatear_ConForzarPalabraAs_AgregaAs()
        {
            // Preparar
            var configuracion = new ConfiguracionFormateador { ForzarPalabraAs = true };
            var formateador = new Formateador(configuracion);
            var entrada = "select id user_id from users u";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            Assert.Contains("AS user_id", resultado);
            Assert.Contains("AS u", resultado);
        }

        #endregion

        #region Pruebas de JOIN

        [Fact]
        public void Formatear_SelectConInnerJoin_FormateaCorrectamente()
        {
            // Preparar
            var formateador = new Formateador();
            var entrada = "select u.id, o.amount from users u inner join orders o on u.id = o.user_id";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            Assert.Contains("INNER JOIN", resultado);
            Assert.Contains("ON", resultado);
        }

        [Fact]
        public void Formatear_SelectConLeftJoin_FormateaCorrectamente()
        {
            // Preparar
            var formateador = new Formateador();
            var entrada = "select * from users u left join orders o on u.id = o.user_id";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            Assert.Contains("LEFT JOIN", resultado);
        }

        #endregion

        #region Pruebas de expresión CASE

        [Fact]
        public void Formatear_ExpresionCaseBuscada_FormateaCorrectamente()
        {
            // Preparar
            var formateador = new Formateador();
            var entrada = "select case when status = 1 then 'Active' when status = 2 then 'Inactive' else 'Unknown' end from users";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            Assert.Contains("CASE", resultado);
            Assert.Contains("WHEN", resultado);
            Assert.Contains("THEN", resultado);
            Assert.Contains("ELSE", resultado);
            Assert.Contains("END", resultado);
        }

        #endregion

        #region Pruebas de INSERT

        [Fact]
        public void Formatear_SentenciaInsert_FormateaCorrectamente()
        {
            // Preparar
            var formateador = new Formateador();
            var entrada = "insert into users (id, name) values (1, 'test')";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            Assert.Contains("INSERT INTO", resultado);
            Assert.Contains("VALUES", resultado);
        }

        #endregion

        #region Pruebas de UPDATE

        [Fact]
        public void Formatear_SentenciaUpdate_FormateaCorrectamente()
        {
            // Preparar
            var formateador = new Formateador();
            var entrada = "update users set name = 'test' where id = 1";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            Assert.Contains("UPDATE", resultado);
            Assert.Contains("SET", resultado);
            Assert.Contains("WHERE", resultado);
        }

        #endregion

        #region Pruebas de DELETE

        [Fact]
        public void Formatear_SentenciaDelete_FormateaCorrectamente()
        {
            // Preparar
            var formateador = new Formateador();
            var entrada = "delete from users where id = 1";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            Assert.Contains("DELETE", resultado);
            Assert.Contains("WHERE", resultado);
        }

        #endregion

        #region Pruebas de subconsultas

        [Fact]
        public void Formatear_SelectConSubconsulta_FormateaCorrectamente()
        {
            // Preparar
            var formateador = new Formateador();
            var entrada = "select * from users where id in (select user_id from orders)";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            Assert.Contains("IN", resultado);
            Assert.Contains("(", resultado);
        }

        #endregion

        #region Pruebas de FormatearConDetalles

        [Fact]
        public void FormatearConDetalles_SqlValido_DevuelveExito()
        {
            // Preparar
            var formateador = new Formateador();
            var entrada = "select * from users";

            // Actuar
            var resultado = formateador.FormatearConDetalles(entrada);

            // Verificar
            Assert.True(resultado.EsExitoso);
            Assert.False(resultado.TieneErrores);
            Assert.NotNull(resultado.SqlFormateado);
        }

        [Fact]
        public void FormatearConDetalles_SqlInvalido_DevuelveErrores()
        {
            // Preparar
            var formateador = new Formateador();
            var entrada = "select from where";

            // Actuar
            var resultado = formateador.FormatearConDetalles(entrada);

            // Verificar
            Assert.False(resultado.EsExitoso);
            Assert.True(resultado.TieneErrores);
            Assert.NotEmpty(resultado.Errores);
        }

        [Fact]
        public void FormatearConDetalles_SqlInvalido_DevuelveSqlOriginal()
        {
            // Preparar
            var formateador = new Formateador();
            var entrada = "select from where";

            // Actuar
            var resultado = formateador.FormatearConDetalles(entrada);

            // Verificar
            Assert.Equal(entrada, resultado.SqlFormateado);
        }

        [Fact]
        public void FormatearConDetalles_SqlVacio_DevuelveExito()
        {
            // Preparar
            var formateador = new Formateador();
            var entrada = "";

            // Actuar
            var resultado = formateador.FormatearConDetalles(entrada);

            // Verificar
            Assert.True(resultado.EsExitoso);
            Assert.False(resultado.TieneErrores);
        }

        [Fact]
        public void FormatearConDetalles_MensajeError_EsAmigable()
        {
            // Preparar
            var formateador = new Formateador();
            var entrada = "select * from";  // SQL incompleto

            // Actuar
            var resultado = formateador.FormatearConDetalles(entrada);

            // Verificar
            Assert.False(resultado.EsExitoso);
            Assert.NotNull(resultado.MensajeError);
        }

        #endregion

        #region Pruebas de operadores booleanos

        [Fact]
        public void Formatear_ConOperadorAnd_FormateaCorrectamente()
        {
            // Preparar
            var formateador = new Formateador();
            var entrada = "select * from users where status = 1 and type = 2";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            Assert.Contains("AND", resultado);
        }

        [Fact]
        public void Formatear_ConOperadorOr_FormateaCorrectamente()
        {
            // Preparar
            var formateador = new Formateador();
            var entrada = "select * from users where status = 1 or type = 2";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            Assert.Contains("OR", resultado);
        }

        [Fact]
        public void Formatear_ConIsNull_FormateaCorrectamente()
        {
            // Preparar
            var formateador = new Formateador();
            var entrada = "select * from users where name is null";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            Assert.Contains("IS NULL", resultado);
        }

        [Fact]
        public void Formatear_ConIsNotNull_FormateaCorrectamente()
        {
            // Preparar
            var formateador = new Formateador();
            var entrada = "select * from users where name is not null";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            Assert.Contains("IS NOT NULL", resultado);
        }

        [Fact]
        public void Formatear_ConLike_FormateaCorrectamente()
        {
            // Preparar
            var formateador = new Formateador();
            var entrada = "select * from users where name like '%test%'";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            Assert.Contains("LIKE", resultado);
        }

        #endregion

        #region Pruebas de funciones

        [Fact]
        public void Formatear_ConFuncion_FormateaCorrectamente()
        {
            // Preparar
            var formateador = new Formateador();
            var entrada = "select count(*), sum(amount) from orders";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            Assert.Contains("COUNT", resultado);
            Assert.Contains("SUM", resultado);
        }

        #endregion

        #region Pruebas de ORDER BY

        [Fact]
        public void Formatear_OrderBySimple_FormateaCorrectamente()
        {
            // Preparar
            var formateador = new Formateador();
            var entrada = "select id, name from users order by name";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            Assert.Contains("ORDER BY", resultado);
            Assert.Contains("name", resultado);
        }

        [Fact]
        public void Formatear_OrderByDesc_FormateaCorrectamente()
        {
            // Preparar
            var formateador = new Formateador();
            var entrada = "select id, name from users order by name desc";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            Assert.Contains("ORDER BY", resultado);
            Assert.Contains("DESC", resultado);
        }

        [Fact]
        public void Formatear_OrderByAsc_FormateaCorrectamente()
        {
            // Preparar
            var formateador = new Formateador();
            var entrada = "select id, name from users order by name asc";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            Assert.Contains("ORDER BY", resultado);
            Assert.Contains("ASC", resultado);
        }

        [Fact]
        public void Formatear_OrderByMultiplesColumnas_FormateaCorrectamente()
        {
            // Preparar
            var formateador = new Formateador();
            var entrada = "select id, name from users order by name desc, id asc";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            Assert.Contains("ORDER BY", resultado);
            Assert.Contains("DESC", resultado);
            Assert.Contains("ASC", resultado);
        }

        [Fact]
        public void Formatear_OrderByConJoin_FormateaCorrectamente()
        {
            // Preparar
            var formateador = new Formateador();
            var entrada = "select u.id, u.name from users u inner join orders o on u.id = o.user_id order by u.name";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            Assert.Contains("ORDER BY", resultado);
            Assert.Contains("INNER JOIN", resultado);
        }

        [Fact]
        public void Formatear_OrderBySinOrdenExplicito_NoAgregaAsc()
        {
            // Preparar
            var formateador = new Formateador();
            var entrada = "select id from users order by name";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            Assert.Contains("ORDER BY", resultado);
            // No se debe agregar ASC cuando no se especifica explícitamente
            Assert.DoesNotContain("ASC", resultado);
            Assert.DoesNotContain("DESC", resultado);
        }

        [Fact]
        public void Formatear_OrderByEnNuevaLinea_FormateaCorrectamente()
        {
            // Preparar
            var formateador = new Formateador();
            var entrada = "select id from users order by name";

            // Actuar
            var resultado = formateador.Formatear(entrada);

            // Verificar
            // ORDER BY debe estar en su propia línea
            var lineas = resultado.Split('\n');
            Assert.True(lineas.Length > 1);
            Assert.Contains(lineas, linea => linea.Trim().StartsWith("ORDER BY"));
        }

        #endregion
    }
}
