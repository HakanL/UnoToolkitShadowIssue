using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnoApp22;
public class Thing
{
    public string Name { get; set; } = string.Empty;

    private float _glowOpacity = 0.8f;
    public float GlowOpacity
    {
        get
        {
            // Set breakpoint here to see if getter is called
            return _glowOpacity;
        }
        set => _glowOpacity = value;
    }
}
