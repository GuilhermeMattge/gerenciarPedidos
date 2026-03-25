namespace Infraestructure.ConfiguracaoConexaoBanco;

public class ConfigConexaoBanco
{
    /// <summary>
    /// Retorna o caminho absoluto do banco SQLite na raiz do projeto.
    /// Sobe a árvore de diretórios a partir do executável até encontrar o .csproj ou .sln.
    /// </summary>
    public static string ObterCaminhoRaizProjeto()
    {
        var diretorioAtual = new DirectoryInfo(AppContext.BaseDirectory);

        while (diretorioAtual != null)
        {
            var temArquivoProjeto = diretorioAtual
                .GetFiles("*.csproj")
                .Concat(diretorioAtual.GetFiles("*.sln"))
                .Any();

            if (temArquivoProjeto)
                return diretorioAtual.FullName;

            diretorioAtual = diretorioAtual.Parent;
        }

        // Fallback: usa o diretório do executável
        return AppContext.BaseDirectory;
    }

    public static string ObterStringConexao(string nomeArquivo = "banco.db")
    {
        var raiz = ObterCaminhoRaizProjeto();
        var caminhoBanco = Path.Combine(raiz, nomeArquivo);
        return $"Data Source={caminhoBanco}";
    }
}