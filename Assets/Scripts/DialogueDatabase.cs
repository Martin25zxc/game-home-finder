using System.Collections.Generic;
using UnityEngine;

public static class DialogueDatabase
{
    public static readonly List<DialogueEntry> AllDialogues = new()
    {
        // ============================================================
        //  PRESTIGIO BAJO — Pensamientos (ansiedad)
        // ============================================================
        new DialogueEntry(
            "prestigio_bajo_01",
            DialogueGroup.PrestigioBajo,
            DialogueSpeaker.ProtagonistThought,
            "Uff… esto está empeorando... ¿y si hoy también no llego?"
        ),

        new DialogueEntry(
            "prestigio_bajo_02",
            DialogueGroup.PrestigioBajo,
            DialogueSpeaker.ProtagonistThought,
            "No, no, nooo, el jefe me va a matar si sigo así"
        ),

        new DialogueEntry(
            "prestigio_bajo_03",
            DialogueGroup.PrestigioBajo,
            DialogueSpeaker.ProtagonistThought,
            "¿Por qué no estoy logrando cerrar nada? ¡Daleee, pensá!"
        ),

        new DialogueEntry(
            "prestigio_bajo_04",
            DialogueGroup.PrestigioBajo,
            DialogueSpeaker.ProtagonistThought,
            "Cada casa vacía es un paso más cerca del despido…"
        ),

        new DialogueEntry(
            "prestigio_bajo_05",
            DialogueGroup.PrestigioBajo,
            DialogueSpeaker.ProtagonistThought,
            "Tengo que remontar YA o me rajan…"
        ),

        new DialogueEntry(
            "prestigio_bajo_06",
            DialogueGroup.PrestigioBajo,
            DialogueSpeaker.ProtagonistThought,
            "Tranquilo… tranquilo… aunque no sé cuánto más aguanto"
        ),

        // ============================================================
        //  PRESTIGIO MEDIO — Pensamientos (nervios controlados)
        // ============================================================
        new DialogueEntry(
            "prestigio_medio_01",
            DialogueGroup.PrestigioMedio,
            DialogueSpeaker.ProtagonistThought,
            "Bueno… voy zafando, pero no puedo relajarme"
        ),

        new DialogueEntry(
            "prestigio_medio_02",
            DialogueGroup.PrestigioMedio,
            DialogueSpeaker.ProtagonistThought,
            "Estoy ahí… si me esfuerzo un poco más, salgo adelante"
        ),

        new DialogueEntry(
            "prestigio_medio_03",
            DialogueGroup.PrestigioMedio,
            DialogueSpeaker.ProtagonistThought,
            "No voy mal, pero podría ir mucho mejor"
        ),

        new DialogueEntry(
            "prestigio_medio_04",
            DialogueGroup.PrestigioMedio,
            DialogueSpeaker.ProtagonistThought,
            "Una buena venta y subo un poco el ánimo"
        ),

        // ============================================================
        //  PRESTIGIO ALTO — Pensamientos optimistas
        // ============================================================
        new DialogueEntry(
            "prestigio_alto_01",
            DialogueGroup.PrestigioAlto,
            DialogueSpeaker.ProtagonistThought,
            "¡Vamos! Estoy empezando a levantar cabeza"
        ),

        new DialogueEntry(
            "prestigio_alto_02",
            DialogueGroup.PrestigioAlto,
            DialogueSpeaker.ProtagonistThought,
            "¡Así sí! Esta es la que vaaa"
        ),

        new DialogueEntry(
            "prestigio_alto_03",
            DialogueGroup.PrestigioAlto,
            DialogueSpeaker.ProtagonistThought,
            "Si sigo así, capaz hasta me da para tener mi propia inmobiliaria un día…"
        ),

        new DialogueEntry(
            "prestigio_alto_04",
            DialogueGroup.PrestigioAlto,
            DialogueSpeaker.ProtagonistThought,
            "No puedo creerlo, ¡me está saliendo todo bien!"
        ),

        // ============================================================
        //  JEFE PRESION
        // ============================================================
        new DialogueEntry(
            "jefe_presion_01",
            DialogueGroup.JefePresion,
            DialogueSpeaker.Boss,
            "¿¡Esto es todo lo que hiciste hoy!?",
            10f
        ),

        new DialogueEntry(
            "jefe_presion_02",
            DialogueGroup.JefePresion,
            DialogueSpeaker.Boss,
            "¡Movete! Necesito resultados YA",
            10f
        ),

        new DialogueEntry(
            "jefe_presion_03",
            DialogueGroup.JefePresion,
            DialogueSpeaker.Boss,
            "¿De verdad pensás que con ese ritmo vas a conservar el trabajo?",
            10f
        ),

        new DialogueEntry(
            "jefe_presion_04",
            DialogueGroup.JefePresion,
            DialogueSpeaker.Boss,
            "Otra casa vacía… no sé para qué te pago",
            10f
        ),

        new DialogueEntry(
            "jefe_presion_05",
            DialogueGroup.JefePresion,
            DialogueSpeaker.Boss,
            "¡Vamos! ¡Vendé algo de una vez!",
            10f
        ),

        new DialogueEntry(
            "jefe_presion_06",
            DialogueGroup.JefePresion,
            DialogueSpeaker.Boss,
            "Si seguís así… hablamos a fin de mes",
            10f
        ),

        // ============================================================
        //  TUTORIAL
        // ============================================================
        new DialogueEntry(
            "tutorial_01",
            DialogueGroup.Tutorial,
            DialogueSpeaker.Info,
            "Arrastrá un cliente a una propiedad para intentar un match. Observa sus necesidades y presupuesto"
        ),

        new DialogueEntry(
            "tutorial_02",
            DialogueGroup.Tutorial,
            DialogueSpeaker.Info,
            "Si un cliente espera demasiado, perderás prestigio. Si lo asignas incorrectamente, su \"paciencia\" disminuirá"
        ),

        new DialogueEntry(
            "tutorial_03",
            DialogueGroup.Tutorial,
            DialogueSpeaker.Info,
            "Lograr vender una casa te da %10 de comisión. Las casas ocupadas se reactivan después de un tiempo"
        ),

        new DialogueEntry(
            "tutorial_04",
            DialogueGroup.Tutorial,
            DialogueSpeaker.Info,
            "Podes invertir $3.000 para evitar que las barras lleguen a cero"
        ),

         new DialogueEntry(
            "tutorial_05",
            DialogueGroup.Tutorial,
            DialogueSpeaker.Info,
            "Podes desaparecer los mensajes haciendo click en ellos"
        ),

        // ============================================================
        //  CLIENTE PERDIDO
        // ============================================================
        new DialogueEntry(
            "cliente_perdido_01",
            DialogueGroup.ClientePerdido,
            DialogueSpeaker.ProtagonistThought,
            "Ay… perdí un cliente. Eso me va a costar"
        ),

        new DialogueEntry(
            "cliente_perdido_02",
            DialogueGroup.ClientePerdido,
            DialogueSpeaker.ProtagonistThought,
            "No lo pude atender a tiempo… qué bajón"
        ),

        new DialogueEntry(
            "cliente_perdido_03",
            DialogueGroup.ClientePerdido,
            DialogueSpeaker.ProtagonistThought,
            "Otro que se me va… tengo que organizarme mejor"
        ),

        // ============================================================
        //  CLIENTE ASIGNADO — Exito en un match
        // ============================================================
        new DialogueEntry(
            "cliente_asignado_01",
            DialogueGroup.ClienteAsignado,
            DialogueSpeaker.ProtagonistThought,
            "¡Vamos! Una venta más asegurada!"
        ),

        new DialogueEntry(
            "cliente_asignado_02",
            DialogueGroup.ClienteAsignado,
            DialogueSpeaker.ProtagonistThought,
            "Listo, este cliente quedó satisfecho! Buen trabajo!"
        ),

        new DialogueEntry(
            "cliente_asignado_03",
            DialogueGroup.ClienteAsignado,
            DialogueSpeaker.ProtagonistThought,
            "VAMOOOO… esto me puede salvar el día"
        ),

        // ============================================================
        //  RESPAWN DE VIVIENDA
        // ============================================================
        new DialogueEntry(
            "revive_casa_01",
            DialogueGroup.RespawnVivienda,
            DialogueSpeaker.Info,
            "Una propiedad volvió a estar disponible"
        ),

        new DialogueEntry(
            "revive_casa_02",
            DialogueGroup.RespawnVivienda,
            DialogueSpeaker.Info,
            "Casa lista para recibir nuevos clientes"
        ),

        new DialogueEntry(
            "revive_casa_03",
            DialogueGroup.RespawnVivienda,
            DialogueSpeaker.Info,
            "Otra oportunidad para cerrar un trato"
        ), 
        
        // ============================================================
        //  FACTURAS Y GASTOS     FacturaVisa, FacturaCredito, FacturaRopa,
        // ============================================================
        new DialogueEntry(
            "invoice_01",
            DialogueGroup.FacturaVisa,
            DialogueSpeaker.Invoice,
            "Has recibido una factura de tu tarjeta Visa por $300",
            3600f,
            300f
        ),

        new DialogueEntry(
            "invoice_02",
            DialogueGroup.FacturaVisa,
            DialogueSpeaker.Invoice,
            "Llego la factura mensual de tu tarjeta Visa por $350",
            3600f,
            350f
        ),

        new DialogueEntry(
            "invoice_03",
            DialogueGroup.FacturaVisa,
            DialogueSpeaker.Invoice,
            "Toca pagar la factura de tu tarjeta Visa: $300",
            3600f,
            300f
        ),
        new DialogueEntry(
            "invoice_04",
            DialogueGroup.FacturaCredito,
            DialogueSpeaker.Invoice,
            "Hay que pagar la cuota del auto: $350",
            3600f,
            350f
        ),

        new DialogueEntry(
            "invoice_05",
            DialogueGroup.FacturaCredito,
            DialogueSpeaker.Invoice,
            "Pago mensual del credito hipotecario: $400",
            3600f,
            400f
        ),

        new DialogueEntry(
            "invoice_06",
            DialogueGroup.FacturaRopa,
            DialogueSpeaker.Invoice,
            "Se te rompio tu camisa favorita, compras una nueva por $225",
            3600f,
            225f
        ),

        new DialogueEntry(
            "invoice_07",
            DialogueGroup.FacturaRopa,
            DialogueSpeaker.Invoice,
            "Las zapas se ven terribles, compras un par nuevo por $210",
            3600f,
            210f
        ),

        new DialogueEntry(
            "invoice_08",
            DialogueGroup.FacturaRopa,
            DialogueSpeaker.Invoice,
            "Se largo la lluvia y no tenes abrigo, compras un impermeable por $250",
            3600f,
            250f
        ),
    };
}

[System.Serializable]
public class DialogueEntry
{
    public string id;
    public DialogueGroup group;
    public DialogueSpeaker speaker;
    [TextArea] public string text;
    public float duration = 5f;
    public float cost = 0f;
    public DialogueEntry(string id, DialogueGroup group, DialogueSpeaker speaker, string text, float duration = 5f, float cost = 0f)
    {
        this.id = id;
        this.group = group;
        this.speaker = speaker;
        this.text = text;
        this.duration = duration;
        this.cost = cost;
    }
}