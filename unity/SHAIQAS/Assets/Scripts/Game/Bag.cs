// SHAIQAS · ӘДІС ЖАТТЫҒУЫ: ағаш сөреге ілінген жаттығу қабы (груша) — сурет, жаттығу тақтасы (тізбек, зақым)
// және әдістер кітабындағы көрсетілім терезесі (әдіс ұрыста қалай жұмыс істейді).
using UnityEngine;

public partial class FightView
{
    static readonly int WOOD = Col.Pack(122, 78, 40, 255), WOOD_D = Col.Pack(82, 50, 26, 255), INK = Col.Pack(18, 10, 6, 240);
    static readonly int LEATHER = Col.Pack(150, 86, 44, 255), LEATHER_D = Col.Pack(104, 56, 28, 255), STRAP = Col.Pack(70, 38, 20, 255), ROPE = Col.Pack(196, 168, 120, 255);
    static float[] bx2 = new float[2], by2 = new float[2];
    static void Seg(VMesh v, float x0, float y0, float x1, float y1, float w) { bx2[0] = x0; by2[0] = y0; bx2[1] = x1; by2[1] = y1; v.Stroke(bx2, by2, 2, w, true); }

    /// <summary>Ағаш сөре (екі діңгек, көлденең арқалық) және ілулі қап — тербеліс бұрышы f.bagA.</summary>
    void BagDraw(VMesh v, Fighter f)
    {
        float g = Db.GROUND, cx = f.bagX, top = g - 476, px = cx, py = top + 8;
        // сөре: алдымен қара сия жиегі, сосын ағаш
        for (int pass = 0; pass < 2; pass++)
        {
            int c = pass == 0 ? INK : WOOD, cd = pass == 0 ? INK : WOOD_D; float e = pass == 0 ? 4 : 0;
            v.FillC(c); Seg(v, cx - 150, g + 4, cx - 136, top, 16 + e); Seg(v, cx + 150, g + 4, cx + 136, top, 16 + e);
            v.FillC(cd); Seg(v, cx - 150, g - 120, cx - 60, top + 6, 8 + e); Seg(v, cx + 150, g - 120, cx + 60, top + 6, 8 + e);
            v.FillC(c); Seg(v, cx - 176, top, cx + 176, top, 18 + e);
        }
        v.FillC(WOOD_D); Seg(v, cx - 170, top + 5, cx + 170, top + 5, 4);
        // қап: ілу нүктесінің айналасында бұрылады
        float a = f.bagA;
        v.Save(); v.Translate(px, py); v.Rotate(-a);
        v.FillC(INK); Seg(v, 0, 0, 0, 120, 7); v.FillC(ROPE); Seg(v, 0, 0, 0, 120, 4);
        v.FillC(INK); v.Capsule(0, 168, 48, 0, 392, 48);
        v.FillC(LEATHER); v.Capsule(0, 168, 45, 0, 392, 45);
        v.FillC(LEATHER_D); v.Capsule(-12, 172, 26, -12, 388, 26);     // көлеңкелі жақ (көлем)
        v.FillC(Col.Pack(186, 116, 62, 255)); v.Capsule(18, 176, 10, 18, 380, 10);   // жарық жақ
        v.FillC(STRAP); v.Quad(-46, 120, 46, 120, 40, 142, -40, 142);  // қақпақ
        v.FillC(INK); Seg(v, -40, 132, 0, 120, 3); Seg(v, 40, 132, 0, 120, 3);
        v.FillC(STRAP); v.Quad(-46, 214, 46, 214, 46, 228, -46, 228); v.Quad(-46, 342, 46, 342, 46, 356, -46, 356);   // белдіктер
        v.FillC(Col.WithA(Col.Pack(233, 173, 60, 255), 0.9f)); Painter.RamHorn(v, 0, 288, 2.6f, 3);   // қошқар мүйіз өрнегі
        v.FillC(Col.Pack(60, 30, 14, 160)); for (int i = 0; i < 9; i++) Seg(v, -3, 236 + i * 12, 3, 242 + i * 12, 1.6f);   // тігіс
        if (f.flash > 0) { v.FillC(Col.Pack(255, 250, 236, (int)(Mathf.Clamp01(f.flash / 0.15f) * 0.55f * 255))); v.Capsule(0, 168, 45, 0, 392, 45); }
        v.Restore();
        // жердегі көлеңке тербеліспен жылжиды
        v.FillC(Col.Pack(10, 4, 4, 90)); v.Ellipse(cx + Mathf.Sin(a) * 300, g, 54, 9, 0);
    }

    // ---------- ӘДІС ЖАТТЫҒУЫ: тізбек санағы мен жалпы зақым (оң жақ жоғарыда) ----------
    void TrainHud()
    {
        if (m.paused) return;
        float x = 900, y = 14, w = 356, h = 96;
        Ui.Fill(x, y, w, h, new Color32(14, 10, 26, 210)); Ui.Frame(x, y, w, h, new Color32(244, 197, 92, 150), 1.6f);
        Ui.TextO("ӘДІС ЖАТТЫҒУЫ · ҚАП", x, y + 6, w, 24, 17, Ui.GOLD, TextAnchor.MiddleCenter, true, 2);
        Ui.Text("Ең ұзын тізбек: " + m.bagBest, x + 16, y + 36, w - 32, 22, 15, new Color32(255, 236, 200, 255), TextAnchor.MiddleLeft, true);
        Ui.Text("Жалпы зақым: " + (int)m.bagTotal, x + 16, y + 60, w - 32, 22, 15, new Color32(255, 236, 200, 255), TextAnchor.MiddleLeft, true);
        // тізбек: соңғы соққыдан кейін 1 с көрінеді, саны үлкейіп «атылады»
        if (m.bagCombo >= 2 && m.bagComboT < 1.1f)
        {
            float k = m.bagComboT, a = Mathf.Clamp01((1.1f - k) * 3), pop = 1 + 0.4f * Mathf.Max(0, 1 - k * 8);
            int sz = Mathf.RoundToInt(44 * pop);
            Ui.TextO(m.bagCombo + " ТІЗБЕК!", 760, 130, 500, sz * 1.3f, sz, new Color(1, 0.84f, 0.4f, a), TextAnchor.MiddleRight, true, 3);
        }
    }

    // ---------- ӘДІСТЕР КІТАБЫ: көрсетілім терезесі ----------
    void DemoHud()
    {
        SkDef d = Skills.By(m.demoSkill); if (d == null) return;
        float t = m.demoT % m.DemoCycle(), at = m.DemoCastAt();
        int step = t < 0.5f ? 0 : t < at ? Mathf.Min(d.seq.Length, (int)((t - 0.5f) / 0.32f) + 1) : -1;
        Color kc = Col32(Skills.KIND_COL[Skills.KindIdx(d.kind)]);
        float x = 270, y = 118, w = 740, h = 170;
        Ui.Fill(x, y, w, h, new Color32(14, 10, 26, 225)); Ui.Frame(x, y, w, h, new Color(kc.r, kc.g, kc.b, 0.85f), 2);
        Ui.Img("Art/sk/ic_" + d.kind + "_0", x + 14, y + 14, 64, 64);
        Ui.TextO(d.name, x + 90, y + 12, w - 300, 34, Ui.Fit(d.name, w - 300, 28), Ui.GOLD, TextAnchor.MiddleLeft, true, 2);
        Ui.Text(Skills.KIND_NAME[Skills.KindIdx(d.kind)] + " · " + d.lvl + "-деңгей" + (Skills.Unlocked(d) ? "" : " · әзірге жабық"), x + 90, y + 46, 360, 20, 14, new Color(kc.r, kc.g, kc.b, 1), TextAnchor.MiddleLeft, true);
        Ui.Text(d.desc, x + 16, y + 84, w - 300, 50, 15, new Color32(239, 226, 204, 255), TextAnchor.UpperLeft, false);
        string meta = (d.ult ? "Рух: толық шкала" : d.cost > 0 ? "Рух: " + U.Num(d.cost) : "Рух: керек емес") + " · Күту: " + U.Num(d.cd) + " с";
        Ui.Text(meta, x + 16, y + h - 28, w - 300, 20, 13, new Color(1, 0.83f, 0.42f, 0.9f), TextAnchor.MiddleLeft, true);
        // тізбек: қай перне басылып жатқаны жанады, сосын — әдіс!
        Ui.Text("Пернелер:", x + w - 270, y + 14, 250, 20, 14, new Color(1, 0.9f, 0.75f, 0.8f), TextAnchor.MiddleLeft, true);
        GameRoot.SeqDraw(d, x + w - 262, y + 58, 30, step, false, false);
        if (step < 0) Ui.TextO("ӘДІС!", x + w - 270, y + 80, 250, 40, 30, new Color(kc.r, kc.g, kc.b, 1), TextAnchor.MiddleCenter, true, 2);
        // батырмалар
        bool open = Skills.Unlocked(d);
        if (Ui.DzBtn("ӨЗІҢ БАЙҚАП КӨР", x + w - 268, y + 112, 252, 46, true, open, null, true))
        {
            if (open) { GameRoot.I.StartArena(d.id); Snd.Play("ui_select"); }
        }
        if (Ui.DzBtn("◀ КІТАПҚА ҚАЙТУ", 24, 650, 260, 50, false, true, null, true)) { Snd.Play("ui_back"); GameRoot.I.Go(GameRoot.GUIDE); }
        if (!open) Ui.Fill(x + 120, y + h + 6, w - 240, 26, new Color32(14, 10, 26, 200));
        if (!open) Ui.Text("Бұл әдіс " + d.lvl + "-деңгейде ашылады — әзірге тек көруге болады", x, y + h + 8, w, 22, 15, new Color32(255, 190, 160, 255), TextAnchor.MiddleCenter, true);
    }
}
