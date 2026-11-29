using UnityEngine;


public static class Sons
{
    public const float VolumeTiro = 0.5f;
    public const float VolumeColeta = 0.6f;
    public const float VolumePassoJogador = 0.30f;
    public const float VolumePassoZumbi = 0.22f;
    public const float DistanciaMaximaDoPassoZumbi = 8f;    
    public const float PausaEntrePassosDeZumbi = 0.20f;     
    const int Taxa = 22050;          

    static AudioSource fonte;        
    static AudioClip[] tiros;
    static AudioClip[] coletas;
    static AudioClip[] passosJogador;
    static AudioClip[] passosZumbi;
    public static void Tiro()
    {
        Tocar(tiros, VolumeTiro);
    }
    public static void Coleta()
    {
        Tocar(coletas, VolumeColeta);
    }

    public static void PassoJogador()
    {
        Tocar(passosJogador, VolumePassoJogador);
    }
    static float ultimoPassoDeZumbi = -10f;

    public static void PassoZumbi(Vector3 posicao)
    {
        Camera camera = Camera.main;
        if (camera == null) return;
       
        if (Time.time - ultimoPassoDeZumbi < PausaEntrePassosDeZumbi) return;

        float distancia = Vector2.Distance(posicao, camera.transform.position);
        if (distancia >= DistanciaMaximaDoPassoZumbi) return;

        float proximidade = 1f - distancia / DistanciaMaximaDoPassoZumbi;   
        ultimoPassoDeZumbi = Time.time;
        Tocar(passosZumbi, VolumePassoZumbi * proximidade);
    }
    static void Tocar(AudioClip[] opcoes, float volume)
    {
        Preparar();
        if (opcoes == null || opcoes.Length == 0 || volume <= 0f) return;

        AudioClip som = opcoes[Random.Range(0, opcoes.Length)];
        if (som != null) fonte.PlayOneShot(som, volume);
    }

  
    static void Preparar()
    {
        if (fonte != null) return;

        GameObject objeto = new GameObject("Sons");
        Object.DontDestroyOnLoad(objeto);         
        fonte = objeto.AddComponent<AudioSource>();
        fonte.playOnAwake = false;
        fonte.spatialBlend = 0f;                  

        if (tiros == null)
        {
            tiros = Opcoes("tiro", GerarTiro(1), GerarTiro(2), GerarTiro(3));
            coletas = Opcoes("coleta", GerarColeta());
            passosJogador = Opcoes("passo", GerarPasso(1, false), GerarPasso(2, false), GerarPasso(3, false));
            passosZumbi = Opcoes("passo_zumbi", GerarPasso(4, true), GerarPasso(5, true), GerarPasso(6, true));
        }
    }
    static AudioClip[] Opcoes(string nomeDoArquivo, params AudioClip[] padrao)
    {
        AudioClip seu = Resources.Load<AudioClip>("Sons/" + nomeDoArquivo);
        if (seu != null) return new AudioClip[] { seu };
        return padrao;
    }
    static AudioClip Criar(string nome, float[] amostras)
    {
        AudioClip clipe = AudioClip.Create(nome, amostras.Length, 1, Taxa, false);
        clipe.SetData(amostras, 0);
        return clipe;
    }
    static AudioClip GerarTiro(int semente)
    {
        System.Random sorteio = new System.Random(semente);
        float[] dados = new float[(int)(Taxa * 0.28f)];
        float fase = 0f;
        float suave = 0f;

        for (int i = 0; i < dados.Length; i++)
        {
            float t = i / (float)Taxa;
            float ruido = (float)(sorteio.NextDouble() * 2.0 - 1.0);
            suave += (ruido - suave) * 0.45f;                      

            float frequencia = 45f + 170f * Mathf.Exp(-t * 18f);   
            fase += 2f * Mathf.PI * frequencia / Taxa;
            float pancada = Mathf.Sin(fase) * Mathf.Exp(-t * 13f);

            float estalo = (ruido * 0.4f + suave * 0.6f) * Mathf.Exp(-t * 26f);
            dados[i] = Mathf.Clamp(estalo * 0.9f + pancada * 0.8f, -1f, 1f);
        }
        return Criar("tiro" + semente, dados);
    }

   
    static AudioClip GerarColeta()
    {
        float[] dados = new float[(int)(Taxa * 0.24f)];
        float fase = 0f;

        for (int i = 0; i < dados.Length; i++)
        {
            float t = i / (float)Taxa;
            bool segundaNota = t >= 0.08f;
            float frequencia = segundaNota ? 1320f : 880f;
            float tempoDaNota = segundaNota ? t - 0.08f : t;

            fase += 2f * Mathf.PI * frequencia / Taxa;
            float volume = Mathf.Exp(-tempoDaNota * 14f);
            dados[i] = (Mathf.Sin(fase) * 0.6f + Mathf.Sin(fase * 2f) * 0.15f) * volume;
        }
        return Criar("coleta", dados);
    }

    
    static AudioClip GerarPasso(int semente, bool zumbi)
    {
        System.Random sorteio = new System.Random(semente);
        float duracao = zumbi ? 0.13f : 0.09f;
        float[] dados = new float[(int)(Taxa * duracao)];

        float cortaAgudos = (zumbi ? 0.12f : 0.28f) + semente * 0.005f;    
        float cortaGraves = 0.06f;                                        
        float agudos = 0f, graves = 0f;
        float rapidez = zumbi ? 34f : 55f;                              

        for (int i = 0; i < dados.Length; i++)
        {
            float t = i / (float)Taxa;
            float ruido = (float)(sorteio.NextDouble() * 2.0 - 1.0);

            agudos += (ruido - agudos) * cortaAgudos;       
            graves += (agudos - graves) * cortaGraves;     
            float medio = agudos - graves;                  

            float entrada = Mathf.Clamp01(t / 0.004f);     
            dados[i] = medio * entrada * Mathf.Exp(-t * rapidez);
        }
        float maior = 0.0001f;
        for (int i = 0; i < dados.Length; i++) maior = Mathf.Max(maior, Mathf.Abs(dados[i]));
        for (int i = 0; i < dados.Length; i++) dados[i] = dados[i] / maior * 0.9f;

        return Criar((zumbi ? "passoZumbi" : "passo") + semente, dados);
    }
}
