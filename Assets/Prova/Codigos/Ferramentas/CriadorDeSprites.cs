using UnityEngine;
public static class CriadorDeSprites
{

    public static Sprite Municao()
    {
        Color borda = new Color(0.20f, 0.14f, 0.02f);
        Color tampa = new Color(0.82f, 0.62f, 0.08f);
        Color fundo = new Color(0.96f, 0.78f, 0.14f);
        Color sombra = new Color(0.70f, 0.50f, 0.05f);
        Color bala = new Color(0.45f, 0.25f, 0.04f);
        Color ponta = new Color(0.95f, 0.85f, 0.45f);

        Texture2D t = NovaImagem();
        Preencher(t, Color.clear);

       
        Retangulo(t, 1, 7, 1, 3, borda);
        Retangulo(t, 1, 8, 1, 1, sombra);

       
        Retangulo(t, 3, 2, 10, 11, borda);
        Retangulo(t, 2, 3, 12, 9, borda);

      
        Retangulo(t, 3, 9, 10, 3, tampa);
        Retangulo(t, 3, 3, 10, 6, fundo);
        Retangulo(t, 3, 3, 10, 1, sombra);

       
        Retangulo(t, 3, 9, 10, 1, borda);
        Retangulo(t, 7, 9, 2, 2, sombra);

        
        Retangulo(t, 4, 5, 2, 3, bala);
        Retangulo(t, 7, 5, 2, 3, bala);
        Retangulo(t, 10, 5, 2, 3, bala);

       
        Retangulo(t, 4, 8, 2, 1, ponta);
        Retangulo(t, 7, 8, 2, 1, ponta);
        Retangulo(t, 10, 8, 2, 1, ponta);

        return Finalizar(t);
    }

    public static Sprite KitMedico()
    {
        Color borda = new Color(0.22f, 0.24f, 0.28f);
        Color corpoClaro = new Color(0.96f, 0.97f, 0.99f);
        Color corpoSombra = new Color(0.78f, 0.82f, 0.87f);
        Color cruzVermelha = new Color(0.88f, 0.12f, 0.14f);
        Color cruzBrilho = new Color(1.00f, 0.35f, 0.35f);
        Color cruzSombra = new Color(0.60f, 0.05f, 0.07f);
        Color trava = new Color(0.55f, 0.58f, 0.64f);

        Texture2D t = NovaImagem();
        Preencher(t, Color.clear);

       
        Retangulo(t, 5, 12, 6, 3, borda);
        Retangulo(t, 6, 13, 4, 1, corpoClaro);

      
        Retangulo(t, 3, 2, 10, 10, borda);
        Retangulo(t, 2, 3, 12, 8, borda);

       
        Retangulo(t, 3, 4, 10, 7, corpoClaro);
        Retangulo(t, 3, 3, 10, 1, corpoSombra);
        Retangulo(t, 4, 10, 8, 1, corpoClaro);

        Retangulo(t, 7, 9, 2, 1, trava);

      
        Retangulo(t, 7, 5, 2, 4, cruzVermelha);
        Retangulo(t, 6, 6, 4, 2, cruzVermelha);

       
        Retangulo(t, 7, 8, 2, 1, cruzBrilho);
        Retangulo(t, 6, 7, 1, 1, cruzBrilho);
        Retangulo(t, 7, 5, 2, 1, cruzSombra);
        Retangulo(t, 9, 6, 1, 1, cruzSombra);

        return Finalizar(t);
    }

    
    public static Sprite Bala()
    {
        Sprite seu = Resources.Load<Sprite>("Sprites/bala");
        if (seu != null) return seu;

        Texture2D t = NovaImagem();
        Preencher(t, Color.clear);
        Retangulo(t, 9, 5, 6, 6, new Color(1f, 0.7f, 0.1f, 0.25f));     
        Retangulo(t, 1, 7, 3, 2, new Color(1f, 0.45f, 0.05f, 0.35f));  
        Retangulo(t, 4, 7, 3, 2, new Color(1f, 0.55f, 0.10f, 0.60f));
        Retangulo(t, 7, 7, 3, 2, new Color(1f, 0.75f, 0.20f, 0.85f));
        Retangulo(t, 10, 7, 3, 2, new Color(1f, 0.95f, 0.50f, 1f));    
        Retangulo(t, 13, 7, 2, 2, Color.white);                         
        return Finalizar(t);
    }
    static Texture2D NovaImagem()
    {
        Texture2D t = new Texture2D(16, 16);
        t.filterMode = FilterMode.Point;
        return t;
    }
    static void Preencher(Texture2D t, Color cor)
    {
        for (int x = 0; x < 16; x++)
            for (int y = 0; y < 16; y++)
                t.SetPixel(x, y, cor);
    }
    static void Retangulo(Texture2D t, int x0, int y0, int largura, int altura, Color cor)
    {
        for (int x = x0; x < x0 + largura; x++)
            for (int y = y0; y < y0 + altura; y++)
                t.SetPixel(x, y, cor);
    }

    static Sprite Finalizar(Texture2D t)
    {
        t.Apply();
        return Sprite.Create(t, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 32f);
    }
}