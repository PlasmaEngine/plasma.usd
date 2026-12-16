// Compiles the engine SDK's unchanged MikkTSpace source (Code/ThirdParty/mikktspace) inside this package. A module
// whose SourceDirectory lies outside the package mirrors that full path below Intermediate, which passes MAX_PATH (cl D8022)
// when the SDK checkout is deep; a source file in the package keeps the intermediate path short.
#include <mikktspace/mikktspace.c>
