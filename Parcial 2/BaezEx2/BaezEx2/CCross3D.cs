using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace BaezEx2
{
    internal class CCross3D
    {
        private List<CCube3D> cubes;
        private float rotationX = 0f;
        private float rotationY = 0f;
        private float rotationZ = 0f;
        private float scaleValue = 1f;
        private float translationX = 0f;
        private float translationY = 0f;
        private float translationZ = 0f;

        public CCross3D()
        {
            cubes = new List<CCube3D>();
            BuildCross();
        }
        private void BuildCross()
        {
            AddCube(100, 100, 100, Color.LightCoral);

            AddCube(200, 100, 100, Color.RoyalBlue);
            AddCube(300, 100, 100, Color.RoyalBlue);

            AddCube(0, 100, 100, Color.RoyalBlue);
            AddCube(-100, 100, 100, Color.RoyalBlue);

            AddCube(100, 200, 100, Color.ForestGreen);
            AddCube(100, 300, 100, Color.ForestGreen);

            AddCube(100, 0, 100, Color.ForestGreen);
            AddCube(100, -100, 100, Color.ForestGreen);

            // Eje Z positivo (1,1,2) y (1,1,3)
            AddCube(100, 100, 200, Color.Gold);
            AddCube(100, 100, 300, Color.Gold);

            AddCube(100, 100, 0, Color.Gold);
            AddCube(100, 100, -100, Color.Gold);

        }

        private void AddCube(float x, float y, float z, Color color)
        {
            cubes.Add(new CCube3D(x, y, z, color, Color.Black));
        }

        public List<CCube3D> GetCubes()
        {
            return cubes;
        }

        public void Rotate(float angleX, float angleY, float angleZ)
        {
            rotationX = angleX;
            rotationY = angleY;
            rotationZ = angleZ;
        }

        public void Translate(float dx, float dy, float dz)
        {
            translationX = dx;
            translationY = dy;
            translationZ = dz;
        }

        public void Scale(float scale)
        {
            scaleValue = scale;
        }

        public void GetTransformations(out float rotX, out float rotY, out float rotZ, 
                                       out float scale, out float transX, out float transY, out float transZ)
        {
            rotX = rotationX;
            rotY = rotationY;
            rotZ = rotationZ;
            scale = scaleValue;
            transX = translationX;
            transY = translationY;
            transZ = translationZ;
        }

        public float GetAverageDepth()
        {
            if (cubes.Count == 0) return 0;
            float sum = 0;
            foreach (var cube in cubes)
            {
                sum += cube.Z;
            }
            return sum / cubes.Count;
        }

        public float RotationX
        {
            get { return rotationX; }
            set { rotationX = value; }
        }

        public float RotationY
        {
            get { return rotationY; }
            set { rotationY = value; }
        }

        public float RotationZ
        {
            get { return rotationZ; }
            set { rotationZ = value; }
        }

        public float ScaleValue
        {
            get { return scaleValue; }
            set { scaleValue = value; }
        }

        public float TranslationX
        {
            get { return translationX; }
            set { translationX = value; }
        }

        public float TranslationY
        {
            get { return translationY; }
            set { translationY = value; }
        }

        public float TranslationZ
        {
            get { return translationZ; }
            set { translationZ = value; }
        }
    }
}
