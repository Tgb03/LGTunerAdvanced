using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace LGTunerAdvanced.Data;

internal class SpawnDefault
{
    public static void SpawnSchema()
    {
        var asm = Assembly.GetExecutingAssembly();

        string resourceName = null;
        foreach (var name in asm.GetManifestResourceNames())
        {
            if (name.EndsWith("schema.json"))
            {
                resourceName = name;
                break;
            }
        }

        if (resourceName == null)
            throw new FileNotFoundException($"Embedded resource 'schema.json' not found.");
    }
}
