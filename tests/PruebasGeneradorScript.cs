using TSqlFormatter.Core;
using TSqlFormatter.Core.Parser;
using Xunit;

namespace TSqlFormatter.Tests
{
    public class PruebasGeneradorScript
    {
        private readonly AnalizadorSql _analizador = new();

        [Fact]
        public void Generar_SelectSimple_DevuelveSqlFormateado()
        {
            // Preparar
            var sql = "select id,name from users";
            var resultadoAnalisis = _analizador.AnalizarConResultado(sql);
            var generador = new GeneradorScriptSql();

            // Actuar
            var resultado = generador.Generar(resultadoAnalisis.Fragmento!);

            // Verificar
            Assert.NotNull(resultado);
            Assert.Contains("SELECT", resultado); // Las palabras clave deben estar en mayúsculas
        }

        [Fact]
        public void Generar_ConConfiguracion_AplicaFormatoPalabrasClave()
        {
            // Preparar
            var sql = "select id from users";
            var resultadoAnalisis = _analizador.AnalizarConResultado(sql);
            var configuracion = new ConfiguracionFormateador { FormatoPalabrasClave = FormatoPalabrasClave.Mayusculas };
            var generador = new GeneradorScriptSql(configuracion);

            // Actuar
            var resultado = generador.Generar(resultadoAnalisis.Fragmento!);

            // Verificar
            Assert.Contains("SELECT", resultado);
            Assert.Contains("FROM", resultado);
        }

        [Fact]
        public void Generar_SelectConJoin_FormateaCorrectamente()
        {
            // Preparar
            var sql = "select u.id,o.amount from users u inner join orders o on u.id=o.user_id";
            var resultadoAnalisis = _analizador.AnalizarConResultado(sql);
            var configuracion = new ConfiguracionFormateador
            {
                FormatoPalabrasClave = FormatoPalabrasClave.Mayusculas,
                JoinEnLineaSeparada = true,
                NuevaLineaPorClausula = true
            };
            var generador = new GeneradorScriptSql(configuracion);

            // Actuar
            var resultado = generador.Generar(resultadoAnalisis.Fragmento!);

            // Verificar
            Assert.Contains("SELECT", resultado);
            Assert.Contains("INNER JOIN", resultado);
        }

        [Fact]
        public void Generar_SentenciaInsert_FormateaCorrectamente()
        {
            // Preparar
            var sql = "insert into users(id,name)values(1,'test')";
            var resultadoAnalisis = _analizador.AnalizarConResultado(sql);
            var generador = new GeneradorScriptSql();

            // Actuar
            var resultado = generador.Generar(resultadoAnalisis.Fragmento!);

            // Verificar
            Assert.Contains("INSERT", resultado);
            Assert.Contains("INTO", resultado);
            Assert.Contains("VALUES", resultado);
        }

        [Fact]
        public void Generar_SentenciaUpdate_FormateaCorrectamente()
        {
            // Preparar
            var sql = "update users set name='test'where id=1";
            var resultadoAnalisis = _analizador.AnalizarConResultado(sql);
            var generador = new GeneradorScriptSql();

            // Actuar
            var resultado = generador.Generar(resultadoAnalisis.Fragmento!);

            // Verificar
            Assert.Contains("UPDATE", resultado);
            Assert.Contains("SET", resultado);
            Assert.Contains("WHERE", resultado);
        }

        [Fact]
        public void Generar_SentenciaDelete_FormateaCorrectamente()
        {
            // Preparar
            var sql = "delete from users where id=1";
            var resultadoAnalisis = _analizador.AnalizarConResultado(sql);
            var generador = new GeneradorScriptSql();

            // Actuar
            var resultado = generador.Generar(resultadoAnalisis.Fragmento!);

            // Verificar
            Assert.Contains("DELETE", resultado);
            Assert.Contains("users", resultado);
            Assert.Contains("WHERE", resultado);
        }

        [Fact]
        public void Generar_ExpresionCase_FormateaCorrectamente()
        {
            // Preparar
            var sql = "select case when status=1 then 'A' else 'B' end from users";
            var resultadoAnalisis = _analizador.AnalizarConResultado(sql);
            var generador = new GeneradorScriptSql();

            // Actuar
            var resultado = generador.Generar(resultadoAnalisis.Fragmento!);

            // Verificar
            Assert.Contains("CASE", resultado);
            Assert.Contains("WHEN", resultado);
            Assert.Contains("THEN", resultado);
            Assert.Contains("ELSE", resultado);
            Assert.Contains("END", resultado);
        }
    }
}
