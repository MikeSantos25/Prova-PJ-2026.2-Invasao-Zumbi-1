using UnityEngine;


public class Bala : MonoBehaviour
{
    public float velocidade = 10f;
    public int dano = 1;
    public float tempoDeVida = 1.2f;

    Rigidbody2D corpo;
    Vector2 direcao;

    void Awake()
    {
        corpo = GetComponent<Rigidbody2D>();


        SpriteRenderer desenho = GetComponent<SpriteRenderer>();
        if (desenho != null && desenho.sprite == null) desenho.sprite = CriadorDeSprites.Bala();

        if (desenho != null) CriarRastro(desenho);
    }
    void CriarRastro(SpriteRenderer desenho)
    {
        TrailRenderer rastro = gameObject.AddComponent<TrailRenderer>();
        rastro.material = desenho.sharedMaterial;
        rastro.time = 0.08f;                      
        rastro.startWidth = 0.07f;
        rastro.endWidth = 0f;
        rastro.minVertexDistance = 0.02f;
        rastro.sortingLayerID = desenho.sortingLayerID;
        rastro.sortingOrder = desenho.sortingOrder - 1;

        Gradient cores = new Gradient();
        cores.SetKeys(
            new GradientColorKey[] { new GradientColorKey(new Color(1f, 0.85f, 0.3f), 0f), new GradientColorKey(new Color(1f, 0.4f, 0.05f), 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(0.9f, 0f), new GradientAlphaKey(0f, 1f) });
        rastro.colorGradient = cores;
    }


    public void Disparar(Vector2 paraOnde)
    {
        direcao = paraOnde.normalized;
        float angulo = Mathf.Atan2(direcao.y, direcao.x) * Mathf.Rad2Deg;
        corpo.rotation = angulo;
        transform.rotation = Quaternion.Euler(0f, 0f, angulo);
        Destroy(gameObject, tempoDeVida);
    }
    void FixedUpdate()
    {
        corpo.MovePosition(corpo.position + direcao * velocidade * Time.fixedDeltaTime);
    }
    void OnTriggerEnter2D(Collider2D outro)
    {
        Zumbi zumbi = outro.GetComponent<Zumbi>();
        if (zumbi != null)
        {
            zumbi.LevarDano(dano);
            Destroy(gameObject);
            return;
        }
        if (outro.isTrigger) return;
        if (outro.GetComponent<VidaJogador>() != null) return;
        Destroy(gameObject);
    }
}
