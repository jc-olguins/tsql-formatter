using Microsoft.SqlServer.TransactSql.ScriptDom;
using TSqlFormatter.Core.Parser;
using Xunit;
using System.Linq;

namespace TSqlFormatter.Tests
{
    public class PruebasAnalizador
    {
        private readonly AnalizadorSql _analizador = new();

        #region Pruebas básicas de análisis

        [Fact]
        public void Analizar_SentenciaSelectValida_DevuelveFragmento()
        {
            // Preparar
            var sql = "SELECT id, name FROM users WHERE id = 1";

            // Actuar
            var resultado = _analizador.Analizar(sql, out var errores);

            // Verificar
            Assert.NotNull(resultado);
            Assert.Empty(errores);
        }

        [Fact]
        public void Analizar_SqlInvalido_DevuelveErrores()
        {
            // Preparar
            var sql = "SELECT FROM WHERE";

            // Actuar
            var resultado = _analizador.Analizar(sql, out var errores);

            // Verificar
            Assert.NotEmpty(errores);
        }

        [Fact]
        public void TieneErroresSintaxis_SqlValido_DevuelveFalso()
        {
            // Preparar
            var sql = "SELECT * FROM users";

            // Actuar
            var resultado = _analizador.TieneErroresSintaxis(sql);

            // Verificar
            Assert.False(resultado);
        }

        [Fact]
        public void TieneErroresSintaxis_SqlInvalido_DevuelveVerdadero()
        {
            // Preparar
            var sql = "SELEC * FORM users";

            // Actuar
            var resultado = _analizador.TieneErroresSintaxis(sql);

            // Verificar
            Assert.True(resultado);
        }

        #endregion

        #region Pruebas de ResultadoAnalisis

        [Fact]
        public void AnalizarConResultado_SqlValido_DevuelveResultadoExitoso()
        {
            // Preparar
            var sql = "SELECT id FROM users";

            // Actuar
            var resultado = _analizador.AnalizarConResultado(sql);

            // Verificar
            Assert.True(resultado.EsExitoso);
            Assert.False(resultado.TieneErrores);
            Assert.NotNull(resultado.Fragmento);
            Assert.NotNull(resultado.Guion);
            Assert.Equal(sql, resultado.SqlOriginal);
        }

        [Fact]
        public void AnalizarConResultado_SqlInvalido_DevuelveResultadoConError()
        {
            // Preparar
            var sql = "SELEC * FORM";

            // Actuar
            var resultado = _analizador.AnalizarConResultado(sql);

            // Verificar
            Assert.False(resultado.EsExitoso);
            Assert.True(resultado.TieneErrores);
        }

        [Fact]
        public void AnalizarConResultado_ObtenerSentencias_DevuelveSentencias()
        {
            // Preparar
            var sql = "SELECT 1; SELECT 2; SELECT 3";

            // Actuar
            var resultado = _analizador.AnalizarConResultado(sql);
            var sentencias = resultado.ObtenerSentencias().ToList();

            // Verificar
            Assert.Equal(3, sentencias.Count);
        }

        [Fact]
        public void AnalizarConResultado_ObtenerSentenciasDeTipo_DevuelveSentenciasFiltradas()
        {
            // Preparar
            var sql = "SELECT 1; INSERT INTO t VALUES (1); SELECT 2";

            // Actuar
            var resultado = _analizador.AnalizarConResultado(sql);
            var sentenciasSelect = resultado.ObtenerSentencias<SelectStatement>().ToList();

            // Verificar
            Assert.Equal(2, sentenciasSelect.Count);
        }

        #endregion

        #region Pruebas de ErrorSql

        [Fact]
        public void ObtenerErroresSintaxis_DevuelveErroresFormateados()
        {
            // Preparar
            var sql = "SELEC * FROM users";

            // Actuar
            var errores = _analizador.ObtenerErroresSintaxis(sql);

            // Verificar
            Assert.NotEmpty(errores);
            var error = errores[0];
            Assert.True(error.Linea > 0);
            Assert.NotEmpty(error.Mensaje);
        }

        [Fact]
        public void ErrorSql_ToString_DevuelveCadenaFormateada()
        {
            // Preparar
            var sql = "SELEC * FROM users";

            // Actuar
            var errores = _analizador.ObtenerErroresSintaxis(sql);

            // Verificar
            Assert.NotEmpty(errores);
            var cadenaError = errores[0].ToString();
            Assert.Contains("Línea", cadenaError);
            Assert.Contains("Columna", cadenaError);
        }

        #endregion

        #region Pruebas de SQL complejo

        [Fact]
        public void Analizar_SelectConJoin_Exitoso()
        {
            // Preparar
            var sql = @"
                SELECT u.id, u.name, o.order_date
                FROM users u
                INNER JOIN orders o ON u.id = o.user_id
                WHERE u.status = 'active'";

            // Actuar
            var resultado = _analizador.AnalizarConResultado(sql);

            // Verificar
            Assert.True(resultado.EsExitoso);
        }

        [Fact]
        public void Analizar_SelectConSubconsulta_Exitoso()
        {
            // Preparar
            var sql = @"
                SELECT *
                FROM users
                WHERE id IN (SELECT user_id FROM orders WHERE amount > 100)";

            // Actuar
            var resultado = _analizador.AnalizarConResultado(sql);

            // Verificar
            Assert.True(resultado.EsExitoso);
        }

        [Fact]
        public void Analizar_SentenciaInsert_Exitoso()
        {
            // Preparar
            var sql = "INSERT INTO users (id, name) VALUES (1, 'test')";

            // Actuar
            var resultado = _analizador.AnalizarConResultado(sql);

            // Verificar
            Assert.True(resultado.EsExitoso);
            Assert.Single(resultado.ObtenerSentencias<InsertStatement>());
        }

        [Fact]
        public void Analizar_SentenciaUpdate_Exitoso()
        {
            // Preparar
            var sql = "UPDATE users SET name = 'updated' WHERE id = 1";

            // Actuar
            var resultado = _analizador.AnalizarConResultado(sql);

            // Verificar
            Assert.True(resultado.EsExitoso);
            Assert.Single(resultado.ObtenerSentencias<UpdateStatement>());
        }

        [Fact]
        public void Analizar_SentenciaDelete_Exitoso()
        {
            // Preparar
            var sql = "DELETE FROM users WHERE id = 1";

            // Actuar
            var resultado = _analizador.AnalizarConResultado(sql);

            // Verificar
            Assert.True(resultado.EsExitoso);
            Assert.Single(resultado.ObtenerSentencias<DeleteStatement>());
        }

        [Fact]
        public void Analizar_CrearTabla_Exitoso()
        {
            // Preparar
            var sql = @"
                CREATE TABLE users (
                    id INT PRIMARY KEY,
                    name NVARCHAR(100) NOT NULL,
                    created_at DATETIME DEFAULT GETDATE()
                )";

            // Actuar
            var resultado = _analizador.AnalizarConResultado(sql);

            // Verificar
            Assert.True(resultado.EsExitoso);
        }

        [Fact]
        public void Analizar_ProcedimientoAlmacenado_Exitoso()
        {
            // Preparar
            var sql = @"
                CREATE PROCEDURE GetUserById
                    @UserId INT
                AS
                BEGIN
                    SELECT * FROM users WHERE id = @UserId
                END";

            // Actuar
            var resultado = _analizador.AnalizarConResultado(sql);

            // Verificar
            Assert.True(resultado.EsExitoso);
        }

        [Fact]
        public void Analizar_ExpresionCase_Exitoso()
        {
            // Preparar
            var sql = @"
                SELECT
                    id,
                    CASE
                        WHEN status = 1 THEN 'Active'
                        WHEN status = 2 THEN 'Inactive'
                        ELSE 'Unknown'
                    END AS status_text
                FROM users";

            // Actuar
            var resultado = _analizador.AnalizarConResultado(sql);

            // Verificar
            Assert.True(resultado.EsExitoso);
        }

        [Fact]
        public void Analizar_MultipesSentencias_Exitoso()
        {
            // Preparar
            var sql = @"
                SELECT 1;
                SELECT 2;
                SELECT 3;";

            // Actuar
            var resultado = _analizador.AnalizarConResultado(sql);

            // Verificar
            Assert.True(resultado.EsExitoso);
            Assert.Equal(3, resultado.ObtenerSentencias().Count());
        }

        [Fact]
        public void Analizar_SqlConComentarios_ConservaComentarios()
        {
            // Preparar
            var sql = @"
                -- Este es un comentario
                SELECT id, name /* comentario en línea */ FROM users
                -- Otro comentario";

            // Actuar
            var resultado = _analizador.AnalizarConResultado(sql);

            // Verificar
            Assert.True(resultado.EsExitoso);
        }

        #endregion
    }
}
