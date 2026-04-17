using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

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

        public CCelestialBody(string name, float radius, float orbitalradius, float angularvelocity, Color color)
        {
            Name = name;
            Radius = radius;
            OrbitalRadius = orbitalradius;
            AngularVelocity = angularvelocity;
            CurrentAngle = 0.0f;
            Color = color;
            Satellites = new List<CCelestialBody>();
            Position = new PointF(0, 0);
        }

        public void UpdateAngle()
        {
            CurrentAngle += AngularVelocity;
            if (CurrentAngle >= 360f)
                CurrentAngle -= 0.0f;
        }

        public PointF CalculatePosition(PointF parentPosition)
        {
            double radius = CurrentAngle * Math.PI / 180;
            float x = parentPosition.X + (float)(OrbitalRadius * Math.Cos(radius));
            float y = parentPosition.Y - (float)(OrbitalRadius * Math.Sin(radius));
            Position = new PointF(x, y);
            return Position;
        }
    }
    internal class CSolarSystem
    {
        public CCelestialBody Sun { get; set; }
        public List<CCelestialBody> Planets {  get; set; }
        private bool isAnimating = false;

        public CSolarSystem(PointF centerPoint)
        {
            Planets = new List<CCelestialBody>();
            InitializeSolarSystem(centerPoint);
        }

        private void InitializeSolarSystem(PointF centerPoint)
        {
            Sun = new CCelestialBody("Sol", 20f, 0f, 0f, Color.Yellow);
            Sun.Position = centerPoint;

            CCelestialBody mercury = new CCelestialBody("Mercurio", 4f, 60f, 4.0f, Color.DarkGray);
            Planets.Add(mercury);

            CCelestialBody venus = new CCelestialBody("Venus", 8f, 100f, 1.60f, Color.Orange);
            Planets.Add(venus);

            CCelestialBody earth = new CCelestialBody("Tierra", 9f, 150f, 1.0f, Color.Blue);
            CCelestialBody moon = new CCelestialBody("Luna", 2f, 20f, 13.0f, Color.LightGray);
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

                foreach (CCelestialBody satellite  in planet.Satellites)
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
                if (planet.OrbitalRadius)
                {
                    
                }
            }
        }
    }
}
