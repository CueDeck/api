using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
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
