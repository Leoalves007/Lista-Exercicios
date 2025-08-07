public class Personagem
{
    // Atributos privados (encapsulados)
    private string nome;
    private string categoria;
    private int nivel;
    private int forca;
    private int agilidade;
    private int inteligencia;
    private int vida;

    // Construtor
    public Personagem(string nome, string categoria, int nivel, int forca, int agilidade, int inteligencia, int vida)
    {
        this.nome = nome;
        this.categoria = categoria;
        this.nivel = nivel;
        this.forca = forca;
        this.agilidade = agilidade;
        this.inteligencia = inteligencia;
        this.vida = vida;
    }

    // Getters e Setters com validação

    public string GetNome()
    {
        return nome;
    }

    public void SetNome(string novoNome)
    {
        if (!string.IsNullOrEmpty(novoNome))
        {
            nome = novoNome;
        }
    }

    public string GetCategoria()
    {
        return categoria;
    }

    public void SetCategoria(string novaCategoria)
    {
        if (!string.IsNullOrEmpty(novaCategoria))
        {
            categoria = novaCategoria;
        }
    }

    public int GetNivel()
    {
        return nivel;
    }

    public void SetNivel(int novoNivel)
    {
        if (novoNivel > 0)
        {
            nivel = novoNivel;
        }
    }

    public int GetForca()
    {
        return forca;
    }

    public void SetForca(int novaForca)
    {
        if (novaForca >= 0)
        {
            forca = novaForca;
        }
    }

    public int GetAgilidade()
    {
        return agilidade;
    }

    public void SetAgilidade(int novaAgilidade)
    {
        if (novaAgilidade >= 0)
        {
            agilidade = novaAgilidade;
        }
    }

    public int GetInteligencia()
    {
        return inteligencia;
    }

    public void SetInteligencia(int novaInteligencia)
    {
        if (novaInteligencia >= 0)
        {
            inteligencia = novaInteligencia;
        }
    }

    public int GetVida()
    {
        return vida;
    }

    public void SetVida(int novaVida)
    {
        if (novaVida >= 0)
        {
            vida = novaVida;
        }
    }

    // Método para exibir status do personagem
    public void ExibirStatus()
    {
        Console.WriteLine("===== STATUS DO PERSONAGEM =====");
        Console.WriteLine($"Nome: {nome}");
        Console.WriteLine($"Categoria: {categoria}");
        Console.WriteLine($"Nível: {nivel}");
        Console.WriteLine($"Força: {forca}");
        Console.WriteLine($"Agilidade: {agilidade}");
        Console.WriteLine($"Inteligência: {inteligencia}");
        Console.WriteLine($"Vida: {vida}");
    }
}