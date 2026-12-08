using System.Linq;
using UnityEngine;

namespace MobileGameProject.Pinball
{
    public class ColorBlocks : MonoBehaviour
    {
        [SerializeField] private Color innerColor;
        [SerializeField] private Color outerColor;


        [ContextMenu("Colour Blocks")]
        public void SetColors()
        {
            var lightBlocks = GetComponentsInChildren<LightBlock>();

            var positions = lightBlocks.Select(x => x.transform.position).ToArray();
            var minX = positions.Min(x => x.x);
            var maxX = positions.Max(x => x.x);
            var xDiff = maxX - minX;

            var minZ = positions.Min(x => x.z);
            var maxZ = positions.Max(x => x.z);
            var yDiff = maxZ - minZ;

            Vector3 radialCenter = new Vector3(minX + xDiff / 2, positions[0].y, minZ);

            float maxDistance = positions.Max(x => Vector3.Distance(x, radialCenter));


            foreach (var lightBlock in lightBlocks)
                lightBlock.SetColor(Color.Lerp(innerColor, outerColor, Vector3.Distance(lightBlock.transform.position, radialCenter) / maxDistance));
             
        }
    }
}