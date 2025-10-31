namespace UnoApp22;

public sealed partial class MainPage : Page
{
    public MainPage()
    {
        this.InitializeComponent();
    }

    public List<Thing> Things { get; } = new()
    {
        new Thing { Name = "Thing1", GlowOpacity =0.8f },
        new Thing { Name = "Thing2", GlowOpacity =0.5f },
        new Thing { Name = "Thing3", GlowOpacity =0.2f },
        new Thing { Name = "Thing4", GlowOpacity =1.0f },
        new Thing { Name = "Thing5", GlowOpacity =0.6f },
        new Thing { Name = "Thing6", GlowOpacity =0.3f },
        new Thing { Name = "Thing7", GlowOpacity =0.9f },
        new Thing { Name = "Thing8", GlowOpacity =0.4f },
        new Thing { Name = "Thing9", GlowOpacity =0.7f },
        new Thing { Name = "Thing10", GlowOpacity =0.1f }
    };
}
