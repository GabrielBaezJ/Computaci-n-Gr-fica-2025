using System;
using System.Collections.Generic;
using System.Drawing;

namespace Ex1_Baez_Gabriel
{
    internal class CCelestialBody
    {
        public string Name { get; set; }
        public float Radius { get; set; }
        public float OrbitalRadius { get; set; }
        public float AngularVelocity { get; set; }
        public float CurrentAngle { get; set; }
        public Color Color { get; set; }
        public List<CCelestialBody> Satellites { get; set; }
        public PointF Position { get; set; }

        public CCelestialBody(string name, float radius, float orbitalRadius, float angularVelocity, Color color)
        {
            Name = name;
            Radius = radius;
            OrbitalRadius = orbitalRadius;
            AngularVelocity = angularVelocity;
            CurrentAngle = 0f;
            Color = color;
            Satellites = new List<CCelestialBody>();
            Position = new PointF(0, 0);
        }

        public void UpdateAngle()
        {
            CurrentAngle += AngularVelocity;
            if (CurrentAngle >= 360f)
                CurrentAngle -= 360f;
        }

        public PointF CalculatePosition(PointF parentPosition)
        {
            double radians = CurrentAngle * Math.PI / 180.0;
            float x = parentPosition.X + (float)(OrbitalRadius * Math.Cos(radians));
            float y = parentPosition.Y + (float)(OrbitalRadius * Math.Sin(radians));
            Position = new PointF(x, y);
            return Position;
        }
    }

    internal class CSolarSystem
    {
        public CCelestialBody Sun { get; private set; }
        public List<CCelestialBody> Planets { get; private set; }
        private bool isAnimating = false;

        public CSolarSystem(PointF centerPoint)
        {
            Planets = new List<CCelestialBody>();
            InitializeSolarSystem(centerPoint);
        }

        private void InitializeSolarSystem(PointF centerPoint)
        {
            Sun = new CCelestialBody("Sun", 20f, 0f, 0f, Color.Yellow);
            Sun.Position = centerPoint;

            CCelestialBody mercury = new CCelestialBody("Mercury", 4f, 60f, 4.0f, Color.DarkGray);
            Planets.Add(mercury);

            CCelestialBody venus = new CCelestialBody("Venus", 8f, 100f, 1.6f, Color.Orange);
            Planets.Add(venus);

            CCelestialBody earth = new CCelestialBody("Earth", 9f, 150f, 1.0f, Color.Blue);
            CCelestialBody moon = new CCelestialBody("Moon", 2f, 20f, 13.0f, Color.LightGray);
            earth.Satellites.Add(moon);
            Planets.Add(earth);

            CCelestialBody mars = new CCelestialBody("Mars", 6f, 200f, 0.8f, Color.Red);
            Planets.Add(mars);

            CCelestialBody jupiter = new CCelestialBody("Jupiter", 15f, 270f, 0.4f, Color.BurlyWood);
            CCelestialBody io = new CCelestialBody("Io", 3f, 30f, 10.0f, Color.LemonChiffon);
            jupiter.Satellites.Add(io);
            Planets.Add(jupiter);
        }

        public void UpdateAnimation()
        {
            if (!isAnimating)
                return;

            Sun.UpdateAngle();

            foreach (CCelestialBody planet in Planets)
            {
                planet.UpdateAngle();
                planet.CalculatePosition(Sun.Position);

                foreach (CCelestialBody satellite in planet.Satellites)
                {
                    satellite.UpdateAngle();
                    satellite.CalculatePosition(planet.Position);
                }
            }
        }

        public void DrawSystem(Graphics graphics, PointF centerPoint)
        {
            if (graphics == null)
                return;

            Pen orbitPen = new Pen(Color.Gray, 1f);
            orbitPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;

            foreach (CCelestialBody planet in Planets)
            {
                if (planet.OrbitalRadius > 0)
                {
                    graphics.DrawEllipse(orbitPen, 
                        centerPoint.X - planet.OrbitalRadius, 
                        centerPoint.Y - planet.OrbitalRadius,
                        planet.OrbitalRadius * 2, 
                        planet.OrbitalRadius * 2);
                }

                foreach (CCelestialBody satellite in planet.Satellites)
                {
                    if (satellite.OrbitalRadius > 0)
                    {
                        graphics.DrawEllipse(orbitPen,
                            planet.Position.X - satellite.OrbitalRadius,
                            planet.Position.Y - satellite.OrbitalRadius,
                            satellite.OrbitalRadius * 2,
                            satellite.OrbitalRadius * 2);
                    }
                }
            }

            DrawCelestialBody(graphics, Sun);

            foreach (CCelestialBody planet in Planets)
            {
                DrawCelestialBody(graphics, planet);

                foreach (CCelestialBody satellite in planet.Satellites)
                {
                    DrawCelestialBody(graphics, satellite);
                }
            }

            orbitPen.Dispose();
        }

        private void DrawCelestialBody(Graphics graphics, CCelestialBody body)
        {
            SolidBrush brush = new SolidBrush(body.Color);
            graphics.FillEllipse(brush, 
                body.Position.X - body.Radius, 
                body.Position.Y - body.Radius,
                body.Radius * 2, 
                body.Radius * 2);

            Font font = new Font("Arial", 8);
            StringFormat format = new StringFormat();
            format.Alignment = StringAlignment.Center;
            graphics.DrawString(body.Name, font, Brushes.White,
                new PointF(body.Position.X, body.Position.Y + body.Radius + 10), format);

            brush.Dispose();
            font.Dispose();
            format.Dispose();
        }

        public void StartAnimation()
        {
            isAnimating = true;
        }

        public void PauseAnimation()
        {
            isAnimating = false;
        }

        public void ResetAnimation()
        {
            isAnimating = false;
            ResetAllAngles();
        }

        private void ResetAllAngles()
        {
            Sun.CurrentAngle = 0f;
            foreach (CCelestialBody planet in Planets)
            {
                planet.CurrentAngle = 0f;
                foreach (CCelestialBody satellite in planet.Satellites)
                {
                    satellite.CurrentAngle = 0f;
                }
            }
        }

        public bool IsAnimating
        {
            get { return isAnimating; }
        }

        public string GetSystemInfo()
        {
            string info = "=== SISTEMA SOLAR 2D ===\n";
            info += $"Sol: Pos=({Sun.Position.X:F0}, {Sun.Position.Y:F0}), Radio={Sun.Radius}\n\n";

            foreach (CCelestialBody planet in Planets)
            {
                info += $"{planet.Name}:\n";
                info += $"  Radio: {planet.Radius}\n";
                info += $"  Radio Orbital: {planet.OrbitalRadius}\n";
                info += $"  Velocidad Angular: {planet.AngularVelocity:F2}°/frame\n";
                info += $"  Ángulo: {planet.CurrentAngle:F1}°\n";
                info += $"  Posición: ({planet.Position.X:F0}, {planet.Position.Y:F0})\n";

                if (planet.Satellites.Count > 0)
                {
                    info += "  Satélites:\n";
                    foreach (CCelestialBody satellite in planet.Satellites)
                    {
                        info += $"    {satellite.Name}: Radio={satellite.Radius}, ";
                        info += $"Vel.Angular={satellite.AngularVelocity:F2}°/frame, ";
                        info += $"Ángulo={satellite.CurrentAngle:F1}°\n";
                    }
                }
                info += "\n";
            }

            return info;
        }
    }
}
