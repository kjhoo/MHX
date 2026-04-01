using DocumentFormat.OpenXml.Packaging;

using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace MHX
{

    /// <summary>
    /// NX3(JSON) 역직렬화 시 타입 주입 공격을 막기 위해 "허용된 타입"만 로드하도록 제한하는 바인더.
    /// Newtonsoft.Json의 구버전/신버전 모두 호환되도록 SerializationBinder(레거시) 기반으로 구현.
    /// </summary>
    public sealed class Nx3SafeTypeBinder : SerializationBinder
    {
        private static readonly Dictionary<string, Type> Allowed =
            new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase)
            {
                { typeof(Wire).FullName!, typeof(Wire) },
                { typeof(Resistor).FullName!, typeof(Resistor) },
                { typeof(Thermistor).FullName!, typeof(Thermistor) },
                { typeof(Diode).FullName!, typeof(Diode) },
                { typeof(Capacitor).FullName!, typeof(Capacitor) },
                { typeof(Custom).FullName!, typeof(Custom) },

                // root types
                { typeof(nFile).FullName!, typeof(nFile) },
            };

        public override Type BindToType(string? assemblyName, string typeName)
        {
            if (Allowed.TryGetValue(typeName, out var t))
                return t;

            // 예전 파일이 assembly-qualified name을 저장한 경우 대비
            // "Namespace.Type, Assembly" 형태면 콤마 앞만 추출
            int comma = typeName.IndexOf(',');
            if (comma > 0)
            {
                var shortName = typeName.Substring(0, comma).Trim();
                if (Allowed.TryGetValue(shortName, out t))
                    return t;
            }

            throw new JsonSerializationException($"NX3: 허용되지 않은 타입입니다: {typeName}");
        }
    }
}
