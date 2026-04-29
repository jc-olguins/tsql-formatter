using Microsoft.SqlServer.TransactSql.ScriptDom;
using System.Text;

namespace TSqlFormatter.Core.Rules
{
    /// <summary>
    /// Visitante que recorre el AST SQL y genera la salida formateada.
    /// </summary>
    public class VisitanteFormateado : TSqlFragmentVisitor
    {
        private readonly StringBuilder _salida;
        private readonly ConfiguracionFormateador _configuracion;
        private int _nivelSangria;
        private bool _esPrimerElementoSelect;

        public VisitanteFormateado(ConfiguracionFormateador configuracion)
        {
            _configuracion = configuracion;
            _salida = new StringBuilder();
            _nivelSangria = 0;
        }

        /// <summary>
        /// Obtiene el SQL formateado en la salida.
        /// </summary>
        public string ObtenerSqlFormateado() => _salida.ToString().TrimEnd();

        #region Métodos auxiliares

        private void AgregarPalabraClave(string palabraClave)
        {
            var formateada = _configuracion.FormatoPalabrasClave switch
            {
                FormatoPalabrasClave.Mayusculas => palabraClave.ToUpperInvariant(),
                FormatoPalabrasClave.Minusculas => palabraClave.ToLowerInvariant(),
                FormatoPalabrasClave.PascalCase => APascalCase(palabraClave),
                _ => palabraClave.ToUpperInvariant()
            };
            _salida.Append(formateada);
        }

        private void AgregarSangria()
        {
            for (int i = 0; i < _nivelSangria; i++)
            {
                _salida.Append(_configuracion.UsarTabulacion ? "\t" : new string(' ', _configuracion.TamanoSangria));
            }
        }

        private void AgregarNuevaLinea()
        {
            _salida.AppendLine();
        }

        private void AgregarEspacio()
        {
            _salida.Append(' ');
        }

        private void AgregarComa()
        {
            _salida.Append(',');
        }

        private static string APascalCase(string palabraClave)
        {
            if (string.IsNullOrEmpty(palabraClave)) return palabraClave;
            return char.ToUpperInvariant(palabraClave[0]) + palabraClave.Substring(1).ToLowerInvariant();
        }

        private void AumentarSangria() => _nivelSangria++;
        private void ReducirSangria() => _nivelSangria = System.Math.Max(0, _nivelSangria - 1);

        #endregion

        #region Visitantes de sentencias

        public override void ExplicitVisit(SelectStatement node)
        {
            // Manejar CTEs si están presentes
            if (node.WithCtesAndXmlNamespaces != null)
            {
                node.WithCtesAndXmlNamespaces.Accept(this);
                AgregarNuevaLinea();
            }

            // Visitar la expresión de consulta
            node.QueryExpression?.Accept(this);

            // Cláusula ORDER BY (en QueryExpression)
            if (node.QueryExpression?.OrderByClause != null)
            {
                AgregarNuevaLinea();
                AgregarSangria();
                node.QueryExpression.OrderByClause.Accept(this);
            }
        }

        public override void ExplicitVisit(QuerySpecification node)
        {
            // Palabra clave SELECT
            AgregarPalabraClave("SELECT");

            // DISTINCT/ALL
            if (node.UniqueRowFilter == UniqueRowFilter.Distinct)
            {
                AgregarEspacio();
                AgregarPalabraClave("DISTINCT");
            }

            // Cláusula TOP
            if (node.TopRowFilter != null)
            {
                AgregarEspacio();
                node.TopRowFilter.Accept(this);
            }

            // Elementos SELECT
            AgregarNuevaLinea();
            AumentarSangria();
            _esPrimerElementoSelect = true;
            foreach (var elemento in node.SelectElements)
            {
                if (!_esPrimerElementoSelect)
                {
                    AgregarNuevaLinea();
                }
                AgregarSangria();
                if (!_esPrimerElementoSelect && _configuracion.PosicionComa == PosicionComa.AntesDeColumna)
                {
                    AgregarComa();
                    AgregarEspacio();
                }
                elemento.Accept(this);
                if (!_esPrimerElementoSelect || node.SelectElements.Count == 1)
                {
                    // No agregar coma después del último elemento
                }
                else if (_configuracion.PosicionComa == PosicionComa.DespuesDeColumna &&
                         node.SelectElements.IndexOf(elemento) < node.SelectElements.Count - 1)
                {
                    AgregarComa();
                }
                _esPrimerElementoSelect = false;
            }
            ReducirSangria();

            // Cláusula FROM
            if (node.FromClause != null)
            {
                AgregarNuevaLinea();
                AgregarSangria();
                node.FromClause.Accept(this);
            }

            // Cláusula WHERE
            if (node.WhereClause != null)
            {
                AgregarNuevaLinea();
                AgregarSangria();
                node.WhereClause.Accept(this);
            }

            // Cláusula GROUP BY
            if (node.GroupByClause != null)
            {
                AgregarNuevaLinea();
                AgregarSangria();
                node.GroupByClause.Accept(this);
            }

            // Cláusula HAVING
            if (node.HavingClause != null)
            {
                AgregarNuevaLinea();
                AgregarSangria();
                node.HavingClause.Accept(this);
            }
        }

        public override void ExplicitVisit(FromClause node)
        {
            AgregarPalabraClave("FROM");
            AgregarEspacio();

            for (int i = 0; i < node.TableReferences.Count; i++)
            {
                if (i > 0)
                {
                    AgregarComa();
                    AgregarEspacio();
                }
                node.TableReferences[i].Accept(this);
            }
        }

        public override void ExplicitVisit(WhereClause node)
        {
            AgregarPalabraClave("WHERE");
            AgregarEspacio();
            node.SearchCondition?.Accept(this);
        }

        public override void ExplicitVisit(GroupByClause node)
        {
            AgregarPalabraClave("GROUP BY");
            AgregarEspacio();
            for (int i = 0; i < node.GroupingSpecifications.Count; i++)
            {
                if (i > 0)
                {
                    AgregarComa();
                    AgregarEspacio();
                }
                node.GroupingSpecifications[i].Accept(this);
            }
        }

        public override void ExplicitVisit(HavingClause node)
        {
            AgregarPalabraClave("HAVING");
            AgregarEspacio();
            node.SearchCondition?.Accept(this);
        }

        public override void ExplicitVisit(OrderByClause node)
        {
            AgregarPalabraClave("ORDER BY");
            AgregarEspacio();
            for (int i = 0; i < node.OrderByElements.Count; i++)
            {
                if (i > 0)
                {
                    AgregarComa();
                    AgregarEspacio();
                }
                node.OrderByElements[i].Accept(this);
            }
        }

        #endregion

        #region Visitantes de referencias de tabla

        public override void ExplicitVisit(NamedTableReference node)
        {
            node.SchemaObject?.Accept(this);

            if (node.Alias != null)
            {
                AgregarEspacio();
                if (_configuracion.ForzarPalabraAs)
                {
                    AgregarPalabraClave("AS");
                    AgregarEspacio();
                }
                _salida.Append(node.Alias.Value);
            }
        }

        public override void ExplicitVisit(QualifiedJoin node)
        {
            // Primera tabla
            node.FirstTableReference?.Accept(this);

            // Palabra clave JOIN
            AgregarNuevaLinea();
            var tipoJoin = node.QualifiedJoinType switch
            {
                QualifiedJoinType.Inner => "INNER JOIN",
                QualifiedJoinType.LeftOuter => "LEFT JOIN",
                QualifiedJoinType.RightOuter => "RIGHT JOIN",
                QualifiedJoinType.FullOuter => "FULL JOIN",
                _ => "JOIN"
            };
            AgregarPalabraClave(tipoJoin);
            AgregarEspacio();

            // Segunda tabla
            node.SecondTableReference?.Accept(this);

            // Cláusula ON
            if (node.SearchCondition != null)
            {
                AgregarNuevaLinea();
                AumentarSangria();
                AgregarSangria();
                AgregarPalabraClave("ON");
                AgregarEspacio();
                node.SearchCondition.Accept(this);
                ReducirSangria();
            }
        }

        #endregion

        #region Visitantes de expresiones

        public override void ExplicitVisit(SelectScalarExpression node)
        {
            node.Expression?.Accept(this);

            if (node.ColumnName != null)
            {
                AgregarEspacio();
                if (_configuracion.ForzarPalabraAs)
                {
                    AgregarPalabraClave("AS");
                    AgregarEspacio();
                }
                _salida.Append(node.ColumnName.Value);
            }
        }

        public override void ExplicitVisit(SelectStarExpression node)
        {
            if (node.Qualifier != null)
            {
                node.Qualifier.Accept(this);
                _salida.Append('.');
            }
            _salida.Append('*');
        }

        public override void ExplicitVisit(ColumnReferenceExpression node)
        {
            node.MultiPartIdentifier?.Accept(this);
        }

        public override void ExplicitVisit(MultiPartIdentifier node)
        {
            for (int i = 0; i < node.Identifiers.Count; i++)
            {
                if (i > 0) _salida.Append('.');
                var identificador = node.Identifiers[i];
                if (identificador.QuoteType == QuoteType.SquareBracket)
                {
                    _salida.Append('[');
                    _salida.Append(identificador.Value);
                    _salida.Append(']');
                }
                else if (identificador.QuoteType == QuoteType.DoubleQuote)
                {
                    _salida.Append('"');
                    _salida.Append(identificador.Value);
                    _salida.Append('"');
                }
                else
                {
                    _salida.Append(identificador.Value);
                }
            }
        }

        public override void ExplicitVisit(SchemaObjectName node)
        {
            if (node.ServerIdentifier != null)
            {
                _salida.Append(node.ServerIdentifier.Value);
                _salida.Append('.');
            }
            if (node.DatabaseIdentifier != null)
            {
                _salida.Append(node.DatabaseIdentifier.Value);
                _salida.Append('.');
            }
            if (node.SchemaIdentifier != null)
            {
                _salida.Append(node.SchemaIdentifier.Value);
                _salida.Append('.');
            }
            if (node.BaseIdentifier != null)
            {
                _salida.Append(node.BaseIdentifier.Value);
            }
        }

        public override void ExplicitVisit(IntegerLiteral node)
        {
            _salida.Append(node.Value);
        }

        public override void ExplicitVisit(StringLiteral node)
        {
            _salida.Append('\'');
            _salida.Append(node.Value.Replace("'", "''"));
            _salida.Append('\'');
        }

        public override void ExplicitVisit(NumericLiteral node)
        {
            _salida.Append(node.Value);
        }

        public override void ExplicitVisit(NullLiteral node)
        {
            AgregarPalabraClave("NULL");
        }

        #endregion

        #region Visitantes de comparación y booleanos

        public override void ExplicitVisit(BooleanComparisonExpression node)
        {
            node.FirstExpression?.Accept(this);

            if (_configuracion.EspacioAlrededorOperadores) AgregarEspacio();

            var operador = node.ComparisonType switch
            {
                BooleanComparisonType.Equals => "=",
                BooleanComparisonType.NotEqualToBrackets => "<>",
                BooleanComparisonType.NotEqualToExclamation => "!=",
                BooleanComparisonType.LessThan => "<",
                BooleanComparisonType.LessThanOrEqualTo => "<=",
                BooleanComparisonType.GreaterThan => ">",
                BooleanComparisonType.GreaterThanOrEqualTo => ">=",
                _ => "="
            };
            _salida.Append(operador);

            if (_configuracion.EspacioAlrededorOperadores) AgregarEspacio();

            node.SecondExpression?.Accept(this);
        }

        public override void ExplicitVisit(BooleanBinaryExpression node)
        {
            node.FirstExpression?.Accept(this);

            AgregarNuevaLinea();
            AumentarSangria();
            AgregarSangria();

            var operador = node.BinaryExpressionType switch
            {
                BooleanBinaryExpressionType.And => "AND",
                BooleanBinaryExpressionType.Or => "OR",
                _ => "AND"
            };
            AgregarPalabraClave(operador);
            AgregarEspacio();

            ReducirSangria();

            node.SecondExpression?.Accept(this);
        }

        public override void ExplicitVisit(BooleanParenthesisExpression node)
        {
            _salida.Append('(');
            node.Expression?.Accept(this);
            _salida.Append(')');
        }

        public override void ExplicitVisit(BooleanIsNullExpression node)
        {
            node.Expression?.Accept(this);
            AgregarEspacio();
            AgregarPalabraClave("IS");
            if (node.IsNot)
            {
                AgregarEspacio();
                AgregarPalabraClave("NOT");
            }
            AgregarEspacio();
            AgregarPalabraClave("NULL");
        }

        public override void ExplicitVisit(InPredicate node)
        {
            node.Expression?.Accept(this);
            AgregarEspacio();
            if (node.NotDefined)
            {
                AgregarPalabraClave("NOT");
                AgregarEspacio();
            }
            AgregarPalabraClave("IN");
            AgregarEspacio();

            if (node.Subquery != null)
            {
                // ScalarSubquery ya maneja sus propios paréntesis
                node.Subquery.Accept(this);
            }
            else
            {
                _salida.Append('(');
                for (int i = 0; i < node.Values.Count; i++)
                {
                    if (i > 0)
                    {
                        AgregarComa();
                        AgregarEspacio();
                    }
                    node.Values[i].Accept(this);
                }
                _salida.Append(')');
            }
        }

        public override void ExplicitVisit(LikePredicate node)
        {
            node.FirstExpression?.Accept(this);
            AgregarEspacio();
            if (node.NotDefined)
            {
                AgregarPalabraClave("NOT");
                AgregarEspacio();
            }
            AgregarPalabraClave("LIKE");
            AgregarEspacio();
            node.SecondExpression?.Accept(this);
        }

        public override void ExplicitVisit(BooleanTernaryExpression node)
        {
            node.FirstExpression?.Accept(this);
            AgregarEspacio();
            if (node.TernaryExpressionType == BooleanTernaryExpressionType.NotBetween)
            {
                AgregarPalabraClave("NOT");
                AgregarEspacio();
            }
            AgregarPalabraClave("BETWEEN");
            AgregarEspacio();
            node.SecondExpression?.Accept(this);
            AgregarEspacio();
            AgregarPalabraClave("AND");
            AgregarEspacio();
            node.ThirdExpression?.Accept(this);
        }

        #endregion

        #region Expresión CASE

        public override void ExplicitVisit(SearchedCaseExpression node)
        {
            AgregarPalabraClave("CASE");
            AumentarSangria();

            foreach (var clausulaWhen in node.WhenClauses)
            {
                AgregarNuevaLinea();
                AgregarSangria();
                clausulaWhen.Accept(this);
            }

            if (node.ElseExpression != null)
            {
                AgregarNuevaLinea();
                AgregarSangria();
                AgregarPalabraClave("ELSE");
                AgregarEspacio();
                node.ElseExpression.Accept(this);
            }

            ReducirSangria();
            AgregarNuevaLinea();
            AgregarSangria();
            AgregarPalabraClave("END");
        }

        public override void ExplicitVisit(SimpleCaseExpression node)
        {
            AgregarPalabraClave("CASE");
            AgregarEspacio();
            node.InputExpression?.Accept(this);
            AumentarSangria();

            foreach (var clausulaWhen in node.WhenClauses)
            {
                AgregarNuevaLinea();
                AgregarSangria();
                clausulaWhen.Accept(this);
            }

            if (node.ElseExpression != null)
            {
                AgregarNuevaLinea();
                AgregarSangria();
                AgregarPalabraClave("ELSE");
                AgregarEspacio();
                node.ElseExpression.Accept(this);
            }

            ReducirSangria();
            AgregarNuevaLinea();
            AgregarSangria();
            AgregarPalabraClave("END");
        }

        public override void ExplicitVisit(SearchedWhenClause node)
        {
            AgregarPalabraClave("WHEN");
            AgregarEspacio();
            node.WhenExpression?.Accept(this);
            AgregarEspacio();
            AgregarPalabraClave("THEN");
            AgregarEspacio();
            node.ThenExpression?.Accept(this);
        }

        public override void ExplicitVisit(SimpleWhenClause node)
        {
            AgregarPalabraClave("WHEN");
            AgregarEspacio();
            node.WhenExpression?.Accept(this);
            AgregarEspacio();
            AgregarPalabraClave("THEN");
            AgregarEspacio();
            node.ThenExpression?.Accept(this);
        }

        #endregion

        #region Llamadas a funciones

        public override void ExplicitVisit(FunctionCall node)
        {
            _salida.Append(node.FunctionName.Value.ToUpperInvariant());
            _salida.Append('(');

            for (int i = 0; i < node.Parameters.Count; i++)
            {
                if (i > 0)
                {
                    AgregarComa();
                    AgregarEspacio();
                }
                node.Parameters[i].Accept(this);
            }

            _salida.Append(')');
        }

        public override void ExplicitVisit(ScalarSubquery node)
        {
            _salida.Append('(');
            AgregarNuevaLinea();
            AumentarSangria();
            AgregarSangria();
            node.QueryExpression?.Accept(this);
            ReducirSangria();
            AgregarNuevaLinea();
            AgregarSangria();
            _salida.Append(')');
        }

        #endregion

        #region Expresiones aritméticas

        public override void ExplicitVisit(BinaryExpression node)
        {
            node.FirstExpression?.Accept(this);

            if (_configuracion.EspacioAlrededorOperadores) AgregarEspacio();

            var operador = node.BinaryExpressionType switch
            {
                BinaryExpressionType.Add => "+",
                BinaryExpressionType.Subtract => "-",
                BinaryExpressionType.Multiply => "*",
                BinaryExpressionType.Divide => "/",
                BinaryExpressionType.Modulo => "%",
                _ => "+"
            };
            _salida.Append(operador);

            if (_configuracion.EspacioAlrededorOperadores) AgregarEspacio();

            node.SecondExpression?.Accept(this);
        }

        public override void ExplicitVisit(ParenthesisExpression node)
        {
            _salida.Append('(');
            node.Expression?.Accept(this);
            _salida.Append(')');
        }

        #endregion

        #region Cláusula TOP

        public override void ExplicitVisit(TopRowFilter node)
        {
            AgregarPalabraClave("TOP");
            AgregarEspacio();
            if (node.WithTies)
            {
                _salida.Append('(');
            }
            node.Expression?.Accept(this);
            if (node.WithTies)
            {
                _salida.Append(')');
                AgregarEspacio();
                AgregarPalabraClave("WITH TIES");
            }
            if (node.Percent)
            {
                AgregarEspacio();
                AgregarPalabraClave("PERCENT");
            }
        }

        #endregion

        #region ORDER BY

        public override void ExplicitVisit(ExpressionWithSortOrder node)
        {
            node.Expression?.Accept(this);
            if (node.SortOrder == SortOrder.Descending)
            {
                AgregarEspacio();
                AgregarPalabraClave("DESC");
            }
            else if (node.SortOrder == SortOrder.Ascending)
            {
                AgregarEspacio();
                AgregarPalabraClave("ASC");
            }
        }

        #endregion

        #region Agrupación

        public override void ExplicitVisit(ExpressionGroupingSpecification node)
        {
            node.Expression?.Accept(this);
        }

        #endregion

        #region Sentencia INSERT

        public override void ExplicitVisit(InsertStatement node)
        {
            AgregarPalabraClave("INSERT INTO");
            AgregarEspacio();
            node.InsertSpecification?.Target?.Accept(this);

            // Lista de columnas
            if (node.InsertSpecification?.Columns?.Count > 0)
            {
                AgregarEspacio();
                _salida.Append('(');
                AgregarNuevaLinea();
                AumentarSangria();

                for (int i = 0; i < node.InsertSpecification.Columns.Count; i++)
                {
                    AgregarSangria();
                    if (i > 0 && _configuracion.PosicionComa == PosicionComa.AntesDeColumna)
                    {
                        AgregarComa();
                        AgregarEspacio();
                    }
                    node.InsertSpecification.Columns[i].Accept(this);
                    if (_configuracion.PosicionComa == PosicionComa.DespuesDeColumna &&
                        i < node.InsertSpecification.Columns.Count - 1)
                    {
                        AgregarComa();
                    }
                    AgregarNuevaLinea();
                }

                ReducirSangria();
                AgregarSangria();
                _salida.Append(')');
            }

            // VALUES o SELECT
            if (node.InsertSpecification?.InsertSource != null)
            {
                AgregarNuevaLinea();
                node.InsertSpecification.InsertSource.Accept(this);
            }
        }

        public override void ExplicitVisit(ValuesInsertSource node)
        {
            AgregarPalabraClave("VALUES");
            for (int indiceFila = 0; indiceFila < node.RowValues.Count; indiceFila++)
            {
                if (indiceFila > 0)
                {
                    AgregarComa();
                }
                AgregarNuevaLinea();
                AumentarSangria();
                AgregarSangria();
                _salida.Append('(');

                var fila = node.RowValues[indiceFila];
                for (int i = 0; i < fila.ColumnValues.Count; i++)
                {
                    if (i > 0)
                    {
                        AgregarComa();
                        AgregarEspacio();
                    }
                    fila.ColumnValues[i].Accept(this);
                }

                _salida.Append(')');
                ReducirSangria();
            }
        }

        public override void ExplicitVisit(SelectInsertSource node)
        {
            node.Select?.Accept(this);
        }

        #endregion

        #region Sentencia UPDATE

        public override void ExplicitVisit(UpdateStatement node)
        {
            AgregarPalabraClave("UPDATE");
            AgregarEspacio();
            node.UpdateSpecification?.Target?.Accept(this);

            // Cláusula SET
            if (node.UpdateSpecification?.SetClauses?.Count > 0)
            {
                AgregarNuevaLinea();
                AgregarPalabraClave("SET");
                AgregarNuevaLinea();
                AumentarSangria();

                for (int i = 0; i < node.UpdateSpecification.SetClauses.Count; i++)
                {
                    AgregarSangria();
                    if (i > 0 && _configuracion.PosicionComa == PosicionComa.AntesDeColumna)
                    {
                        AgregarComa();
                        AgregarEspacio();
                    }
                    node.UpdateSpecification.SetClauses[i].Accept(this);
                    if (_configuracion.PosicionComa == PosicionComa.DespuesDeColumna &&
                        i < node.UpdateSpecification.SetClauses.Count - 1)
                    {
                        AgregarComa();
                    }
                    AgregarNuevaLinea();
                }

                ReducirSangria();
            }

            // Cláusula FROM
            if (node.UpdateSpecification?.FromClause != null)
            {
                node.UpdateSpecification.FromClause.Accept(this);
                AgregarNuevaLinea();
            }

            // Cláusula WHERE
            if (node.UpdateSpecification?.WhereClause != null)
            {
                node.UpdateSpecification.WhereClause.Accept(this);
            }
        }

        public override void ExplicitVisit(AssignmentSetClause node)
        {
            node.Column?.Accept(this);
            if (_configuracion.EspacioAlrededorOperadores) AgregarEspacio();
            _salida.Append('=');
            if (_configuracion.EspacioAlrededorOperadores) AgregarEspacio();
            node.NewValue?.Accept(this);
        }

        #endregion

        #region Sentencia DELETE

        public override void ExplicitVisit(DeleteStatement node)
        {
            AgregarPalabraClave("DELETE");
            AgregarEspacio();

            // Tabla destino
            if (node.DeleteSpecification?.Target != null)
            {
                node.DeleteSpecification.Target.Accept(this);
            }

            // Cláusula FROM (para JOINs)
            if (node.DeleteSpecification?.FromClause != null)
            {
                AgregarNuevaLinea();
                node.DeleteSpecification.FromClause.Accept(this);
            }

            // Cláusula WHERE
            if (node.DeleteSpecification?.WhereClause != null)
            {
                AgregarNuevaLinea();
                node.DeleteSpecification.WhereClause.Accept(this);
            }
        }

        #endregion

        #region CREATE TABLE

        public override void ExplicitVisit(CreateTableStatement node)
        {
            AgregarPalabraClave("CREATE TABLE");
            AgregarEspacio();
            node.SchemaObjectName?.Accept(this);
            AgregarNuevaLinea();
            _salida.Append('(');
            AgregarNuevaLinea();
            AumentarSangria();

            for (int i = 0; i < node.Definition?.ColumnDefinitions?.Count; i++)
            {
                AgregarSangria();
                if (i > 0 && _configuracion.PosicionComa == PosicionComa.AntesDeColumna)
                {
                    AgregarComa();
                    AgregarEspacio();
                }
                node.Definition.ColumnDefinitions[i].Accept(this);
                if (_configuracion.PosicionComa == PosicionComa.DespuesDeColumna &&
                    i < node.Definition.ColumnDefinitions.Count - 1)
                {
                    AgregarComa();
                }
                AgregarNuevaLinea();
            }

            ReducirSangria();
            _salida.Append(')');
        }

        public override void ExplicitVisit(ColumnDefinition node)
        {
            _salida.Append(node.ColumnIdentifier?.Value);
            AgregarEspacio();
            node.DataType?.Accept(this);

            // Manejar restricciones
            if (node.Constraints != null)
            {
                foreach (var restriccion in node.Constraints)
                {
                    if (restriccion is NullableConstraintDefinition restriccionNula)
                    {
                        AgregarEspacio();
                        if (restriccionNula.Nullable)
                        {
                            AgregarPalabraClave("NULL");
                        }
                        else
                        {
                            AgregarPalabraClave("NOT NULL");
                        }
                    }
                }
            }

            if (node.DefaultConstraint != null)
            {
                AgregarEspacio();
                AgregarPalabraClave("DEFAULT");
                AgregarEspacio();
                node.DefaultConstraint.Expression?.Accept(this);
            }

            if (node.IdentityOptions != null)
            {
                AgregarEspacio();
                AgregarPalabraClave("IDENTITY");
                if (node.IdentityOptions.IdentitySeed != null || node.IdentityOptions.IdentityIncrement != null)
                {
                    _salida.Append('(');
                    node.IdentityOptions.IdentitySeed?.Accept(this);
                    AgregarComa();
                    AgregarEspacio();
                    node.IdentityOptions.IdentityIncrement?.Accept(this);
                    _salida.Append(')');
                }
            }
        }

        public override void ExplicitVisit(SqlDataTypeReference node)
        {
            AgregarPalabraClave(node.SqlDataTypeOption.ToString());
            if (node.Parameters?.Count > 0)
            {
                _salida.Append('(');
                for (int i = 0; i < node.Parameters.Count; i++)
                {
                    if (i > 0)
                    {
                        AgregarComa();
                        AgregarEspacio();
                    }
                    node.Parameters[i].Accept(this);
                }
                _salida.Append(')');
            }
        }

        #endregion

        #region Variables y parámetros

        public override void ExplicitVisit(VariableReference node)
        {
            _salida.Append('@');
            _salida.Append(node.Name);
        }

        public override void ExplicitVisit(GlobalVariableExpression node)
        {
            _salida.Append("@@");
            _salida.Append(node.Name);
        }

        #endregion

        #region Expresión unaria

        public override void ExplicitVisit(UnaryExpression node)
        {
            var operador = node.UnaryExpressionType switch
            {
                UnaryExpressionType.Negative => "-",
                UnaryExpressionType.Positive => "+",
                UnaryExpressionType.BitwiseNot => "~",
                _ => ""
            };
            _salida.Append(operador);
            node.Expression?.Accept(this);
        }

        #endregion
    }
}
