namespace Shared
{
    public enum ChannelType
    {
        GENERIC,
        // Intensité
        DIMMER,

        // Couleurs
        RED,
        GREEN,
        BLUE,
        WHITE,
        AMBER,
        UV,
        COLOR_WHEEL,
        CTC,

        // Mouvements
        PAN,
        TILT,

        // Optique
        SHUTTER,
        ZOOM,
        FOCUS,
        IRIS,
        FROST,

        // Motifs
        GOBO,

        // Technique
        CONTROL,
        MACRO
    }
}
