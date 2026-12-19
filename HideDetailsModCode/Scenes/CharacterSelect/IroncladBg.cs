using Godot;

namespace HideDetailsMod.HideDetailsModCode.Scenes.CharacterSelect;

public partial class IroncladBg  : Control
{
    [Export]
	private float speed = 0.75f;

    private float angle = 0.0f;

    readonly List<float> Offsets = [0, 0.2f, 0.1f];

    #nullable disable
    private TextureRect armBg;
    private TextureRect head;
    private TextureRect torso;
    private TextureRect pecs;
    private TextureRect armFg;
    #nullable restore

    private Vector2 armBgCenterPoint;
    private Vector2 headCenterPoint;
    private Vector2 torsoCenterPoint;
    private Vector2 pecsCenterPoint;
    private Vector2 armFgCenterPoint;


    public override void _Ready()
    {

        armBg = GetNode<TextureRect>("%ArmBG");
        head = GetNode<TextureRect>("%Head");
        torso = GetNode<TextureRect>("%Torso");
        pecs = GetNode<TextureRect>("%Pecs");
        armFg = GetNode<TextureRect>("%ArmFG");

        if (pecs != null)
        {
            pecsCenterPoint = pecs.Position;
            pecs.PivotOffset = pecs.Size / 2;
        }

        if (armFg != null)
        {
            armFgCenterPoint = armFg.Position;
            armFg.PivotOffset = armFg.Size / 2;
        }

        if (armBg != null)
        {
            armBgCenterPoint = armBg.Position;
            armBg.PivotOffset = armBg.Size / 2;
        }

        if (head != null)
        {
            headCenterPoint = head.Position;
            head.PivotOffset = head.Size / 2;
        }

        

    }

    public override void _Process(double delta)
    {
        angle += speed * (float)delta;
        
        Breath(pecs, pecsCenterPoint, Offsets[1], -7.5f);
        Breath(armBg, armBgCenterPoint, Offsets[0]);
        Breath(armFg, armFgCenterPoint, Offsets[0]);
        Breath(head, headCenterPoint, Offsets[2], 0f, -5f);
    }

    private void Breath(TextureRect obj, Vector2 center, float offset,
        float xMovement = 0, float yMovement = -10f)
    {
        float period = MathF.Pow(Mathf.Sin(angle + offset), 2);

        float x = center.X + (period * xMovement);
        float y = center.Y + (period * yMovement);

        obj.Position = new Vector2(x, y);
    }
}
