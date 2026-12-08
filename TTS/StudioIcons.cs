using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace TTS
{
    // Small vector icons, drawn locally: no emoji fonts or external image dependencies.
    internal static class StudioIcons
    {
        internal static string ForAction(string text)
        {
            text = L.Original(text ?? "").ToLowerInvariant();
            if (text == "configurações") return "settings";
            if (text == "histórico") return "history";
            if (text == "voz e api" || text.StartsWith("gerar")) return "mic";
            if (text == "aplicativo" || text.StartsWith("abrir tts")) return "window";
            if (text == "twitch") return "chat";
            if (text.StartsWith("não me notificar")) return "belloff";
            if (text.StartsWith("configurar")) return "key";
            if (text.StartsWith("atualizar") || text.StartsWith("verificar")) return "refresh";
            if (text.StartsWith("baixar") || text == "ver atualização") return "download";
            if (text.StartsWith("excluir") || text.StartsWith("remover") || text.StartsWith("limpar")) return "trash";
            if (text.StartsWith("salvar")) return "save";
            if (text.StartsWith("pausar")) return "pause";
            if (text.StartsWith("parar")) return "stop";
            if (text == "mudo") return "volume";
            if (text == "ativar som") return "mute";
            if (text.StartsWith("ouvir") || text.StartsWith("reproduzir") || text.StartsWith("continuar") || text.StartsWith("retomar") || text.StartsWith("iniciar")) return "play";
            if (text.StartsWith("desconectar") || text == "sair") return "logout";
            if (text.StartsWith("conectar")) return "login";
            if (text.StartsWith("selecionar") || text.StartsWith("aplicar") || text == "concluir") return "check";
            if (text == "ignorar" || text == "cancelar") return "close";
            return null;
        }

        internal static void DrawContent(Graphics graphics, string text, Font font, Rectangle bounds, Color color, string icon, bool singleLine = false)
        {
            if (icon == null) {
                TextRenderer.DrawText(graphics, text, font, bounds, color, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                return;
            }
            int size = Math.Max(16, (int)Math.Round(18 * graphics.DpiX / 96f));
            int gap = Math.Max(6, size / 3);
            int measured = TextRenderer.MeasureText(graphics, text, font, Size.Empty, TextFormatFlags.SingleLine).Width;
            int width = Math.Min(bounds.Width, measured + size + gap);
            int left = bounds.Left + (bounds.Width - width) / 2;
            Draw(graphics, icon, new Rectangle(left, bounds.Top + (bounds.Height - size) / 2, size, size), color);
            var label = new Rectangle(left + size + gap, bounds.Top, Math.Max(1, width - size - gap), bounds.Height);
            TextRenderer.DrawText(graphics, text, font, label, color, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | (singleLine ? TextFormatFlags.SingleLine : TextFormatFlags.WordBreak) | TextFormatFlags.EndEllipsis);
        }

        internal static void Draw(Graphics graphics, string icon, Rectangle bounds, Color color)
        {
            var state = graphics.Save();
            try {
                graphics.TranslateTransform(bounds.X, bounds.Y);
                graphics.ScaleTransform(bounds.Width / 24f, bounds.Height / 24f);
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var p = new Pen(color, 1.8f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                using (var brush = new SolidBrush(color)) {
                    switch (icon) {
                        case "play": graphics.DrawPolygon(p, new[] { new Point(7, 4), new Point(20, 12), new Point(7, 20) }); break;
                        case "pause": graphics.DrawLine(p, 8, 5, 8, 19); graphics.DrawLine(p, 16, 5, 16, 19); break;
                        case "stop": graphics.DrawRectangle(p, 5, 5, 14, 14); break;
                        case "close": graphics.DrawLine(p, 6, 6, 18, 18); graphics.DrawLine(p, 18, 6, 6, 18); break;
                        case "check": graphics.DrawLines(p, new[] { new Point(4, 12), new Point(9, 17), new Point(20, 6) }); break;
                        case "settings":
                            graphics.DrawEllipse(p, 5, 5, 14, 14); graphics.DrawEllipse(p, 9, 9, 6, 6);
                            for (int i = 0; i < 8; i++) { double a = i * Math.PI / 4; graphics.DrawLine(p, 12 + (float)Math.Cos(a) * 7, 12 + (float)Math.Sin(a) * 7, 12 + (float)Math.Cos(a) * 10, 12 + (float)Math.Sin(a) * 10); } break;
                        case "history": graphics.DrawArc(p, 4, 4, 16, 16, -90, 300); graphics.DrawLines(p, new[] { new Point(2, 5), new Point(3, 11), new Point(8, 8) }); graphics.DrawLines(p, new[] { new Point(12, 7), new Point(12, 12), new Point(16, 14) }); break;
                        case "refresh": graphics.DrawArc(p, 4, 4, 16, 16, 35, 285); graphics.DrawLines(p, new[] { new Point(16, 3), new Point(21, 5), new Point(19, 10) }); break;
                        case "mic": graphics.DrawArc(p, 8, 3, 8, 10, 180, 180); graphics.DrawArc(p, 8, 6, 8, 8, 0, 180); graphics.DrawLine(p, 8, 8, 8, 10); graphics.DrawLine(p, 16, 8, 16, 10); graphics.DrawArc(p, 5, 6, 14, 12, 0, 180); graphics.DrawLine(p, 12, 18, 12, 21); graphics.DrawLine(p, 8, 21, 16, 21); break;
                        case "trash": graphics.DrawLine(p, 4, 6, 20, 6); graphics.DrawLines(p, new[] { new Point(6, 6), new Point(7, 21), new Point(17, 21), new Point(18, 6) }); graphics.DrawRectangle(p, 9, 3, 6, 3); graphics.DrawLine(p, 10, 10, 10, 17); graphics.DrawLine(p, 14, 10, 14, 17); break;
                        case "save": graphics.DrawPolygon(p, new[] { new Point(4, 3), new Point(17, 3), new Point(21, 7), new Point(21, 21), new Point(4, 21) }); graphics.DrawRectangle(p, 8, 3, 8, 6); graphics.DrawRectangle(p, 8, 14, 9, 7); break;
                        case "download": graphics.DrawLines(p, new[] { new Point(4, 16), new Point(4, 21), new Point(20, 21), new Point(20, 16) }); graphics.DrawLine(p, 12, 3, 12, 15); graphics.DrawLines(p, new[] { new Point(7, 10), new Point(12, 15), new Point(17, 10) }); break;
                        case "key": graphics.DrawEllipse(p, 3, 3, 9, 9); graphics.DrawLine(p, 11, 11, 21, 21); graphics.DrawLine(p, 16, 16, 19, 13); graphics.DrawLine(p, 19, 19, 22, 16); break;
                        case "window": graphics.DrawRectangle(p, 3, 4, 18, 16); graphics.DrawLine(p, 3, 9, 21, 9); graphics.FillEllipse(brush, 6, 6, 1.5f, 1.5f); break;
                        case "chat": graphics.DrawPolygon(p, new[] { new Point(3, 4), new Point(21, 4), new Point(21, 17), new Point(11, 17), new Point(6, 21), new Point(6, 17), new Point(3, 17) }); graphics.DrawLine(p, 7, 9, 17, 9); graphics.DrawLine(p, 7, 13, 14, 13); break;
                        case "volume": case "mute":
                            graphics.DrawPolygon(p, new[] { new Point(3, 9), new Point(7, 9), new Point(12, 5), new Point(12, 19), new Point(7, 15), new Point(3, 15) });
                            if (icon == "volume") { graphics.DrawArc(p, 10, 6, 9, 12, -60, 120); graphics.DrawArc(p, 10, 3, 13, 18, -60, 120); }
                            else { graphics.DrawLine(p, 17, 9, 22, 15); graphics.DrawLine(p, 22, 9, 17, 15); } break;
                        case "belloff": graphics.DrawArc(p, 6, 3, 12, 14, 180, 180); graphics.DrawLines(p, new[] { new Point(6, 10), new Point(5, 17), new Point(19, 17), new Point(18, 10) }); graphics.DrawArc(p, 10, 17, 4, 4, 0, 180); graphics.DrawLine(p, 3, 3, 21, 21); break;
                        case "login": case "logout": graphics.DrawLines(p, new[] { new Point(10, 3), new Point(4, 3), new Point(4, 21), new Point(10, 21) }); graphics.DrawLine(p, 9, 12, 21, 12); graphics.DrawLines(p, new[] { new Point(16, 7), new Point(21, 12), new Point(16, 17) }); break;
                    }
                }
            } finally { graphics.Restore(state); }
        }
    }
}
