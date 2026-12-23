#if NETSTANDARD2_0
namespace System.Runtime.CompilerServices;

internal static class IsExternalInit
{
}
#else
// A library compiled against the netstandard2.0 assembly names that assembly's IsExternalInit in every init
// setter it calls. Forward the name to the runtime's type, so those calls still bind when this assembly is loaded.
[assembly: System.Runtime.CompilerServices.TypeForwardedTo(typeof(System.Runtime.CompilerServices.IsExternalInit))]
#endif
