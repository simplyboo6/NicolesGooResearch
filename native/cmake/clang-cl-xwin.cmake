# Cross-compiles Windows x64 (MSVC ABI) binaries on Linux with clang-cl and lld-link against the MSVC CRT and
# Windows SDK that `xwin splat --use-winsysroot-style --preserve-ms-arch-notation` unpacks.
#
# Used both by the plugin build (CMAKE_TOOLCHAIN_FILE via vcpkg's VCPKG_CHAINLOAD_TOOLCHAIN_FILE) and by every vcpkg
# port build (the overlay triplet chainloads this file), so dependencies and the plugin share one compiler and CRT.
#
# Inputs (environment, so vcpkg's per-port CMake processes see the same values):
#   GOOBELT_NATIVE_CACHE  Tool cache holding the splatted SDK in winsysroot/ (default: $HOME/.cache/goobelt-native).
#   GOOBELT_LLVM_BIN      Directory holding clang-cl, lld-link, llvm-lib, llvm-rc and llvm-mt (default: /usr/lib/llvm-19/bin).

set(CMAKE_SYSTEM_NAME Windows)
set(CMAKE_SYSTEM_VERSION 10.0)
set(CMAKE_SYSTEM_PROCESSOR AMD64)

if(DEFINED ENV{GOOBELT_NATIVE_CACHE} AND NOT "$ENV{GOOBELT_NATIVE_CACHE}" STREQUAL "")
    set(_goobelt_cache "$ENV{GOOBELT_NATIVE_CACHE}")
else()
    set(_goobelt_cache "$ENV{HOME}/.cache/goobelt-native")
endif()
set(GOOBELT_WINSYSROOT "${_goobelt_cache}/winsysroot")
if(NOT EXISTS "${GOOBELT_WINSYSROOT}/VC/Tools/MSVC")
    message(FATAL_ERROR "No xwin winsysroot at ${GOOBELT_WINSYSROOT}; run tools/build-native.sh --setup first.")
endif()

if(DEFINED ENV{GOOBELT_LLVM_BIN} AND NOT "$ENV{GOOBELT_LLVM_BIN}" STREQUAL "")
    set(_goobelt_llvm "$ENV{GOOBELT_LLVM_BIN}")
else()
    set(_goobelt_llvm "/usr/lib/llvm-19/bin")
endif()

set(CMAKE_C_COMPILER "${_goobelt_llvm}/clang-cl" CACHE FILEPATH "")
set(CMAKE_CXX_COMPILER "${_goobelt_llvm}/clang-cl" CACHE FILEPATH "")
set(CMAKE_LINKER "${_goobelt_llvm}/lld-link" CACHE FILEPATH "")
set(CMAKE_AR "${_goobelt_llvm}/llvm-lib" CACHE FILEPATH "")
set(CMAKE_RC_COMPILER "${_goobelt_llvm}/llvm-rc" CACHE FILEPATH "")
set(CMAKE_MT "${_goobelt_llvm}/llvm-mt" CACHE FILEPATH "")
set(CMAKE_C_COMPILER_TARGET x86_64-pc-windows-msvc)
set(CMAKE_CXX_COMPILER_TARGET x86_64-pc-windows-msvc)

# /winsysroot finds the CRT and SDK headers and libraries in the xwin layout. -fuse-ld=lld-link covers links that the
# compiler driver performs (CMake's compiler checks). /Zc:preprocessor is what CommonLibSSE asks of MSVC; clang-cl's
# preprocessor is already conforming, so it needs no flag.
set(_goobelt_compile_flags "/winsysroot \"${GOOBELT_WINSYSROOT}\" -fuse-ld=lld-link")
set(CMAKE_C_FLAGS_INIT "${_goobelt_compile_flags}")
set(CMAKE_CXX_FLAGS_INIT "${_goobelt_compile_flags} /EHsc")
set(CMAKE_RC_FLAGS_INIT "/C 65001")

set(_goobelt_link_flags "/winsysroot:\"${GOOBELT_WINSYSROOT}\"")
set(CMAKE_EXE_LINKER_FLAGS_INIT "${_goobelt_link_flags}")
set(CMAKE_SHARED_LINKER_FLAGS_INIT "${_goobelt_link_flags}")
set(CMAKE_MODULE_LINKER_FLAGS_INIT "${_goobelt_link_flags}")

# Release CRT only: xwin ships no debug CRT (msvcrtd.lib), and players never get one. vcpkg passes VCPKG_CRT_LINKAGE
# to each port build; the plugin build leaves it unset and gets the DLL CRT as the triplet does. CMP0091 NEW makes
# older ports' projects honor CMAKE_MSVC_RUNTIME_LIBRARY instead of hard-coded /MD(d) flags.
set(CMAKE_TRY_COMPILE_CONFIGURATION Release)
set(CMAKE_POLICY_DEFAULT_CMP0091 NEW)
if(VCPKG_CRT_LINKAGE STREQUAL "static")
    set(CMAKE_MSVC_RUNTIME_LIBRARY MultiThreaded)
else()
    set(CMAKE_MSVC_RUNTIME_LIBRARY MultiThreadedDLL)
endif()

# llvm-rc does not search the SDK include paths on its own.
file(GLOB _goobelt_sdk_include_dirs LIST_DIRECTORIES true "${GOOBELT_WINSYSROOT}/Windows Kits/10/Include/*")
foreach(_dir IN LISTS _goobelt_sdk_include_dirs)
    string(APPEND CMAKE_RC_FLAGS_INIT " /I \"${_dir}/um\" /I \"${_dir}/shared\"")
endforeach()
