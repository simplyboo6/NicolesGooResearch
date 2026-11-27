cmake_minimum_required(VERSION 3.21)

# GooBeltNative.dll: the optional SKSE plugin of Nicole's Goo Research. Built on Linux by tools/build-native.sh
# (clang-cl, lld-link and the xwin MSVC SDK; see cmake/clang-cl-xwin.cmake).
project(GooBeltNative VERSION 0.1.0 LANGUAGES CXX)

set(CMAKE_CXX_STANDARD 23)
set(CMAKE_CXX_STANDARD_REQUIRED ON)
# The dynamic release CRT (vcruntime140/msvcp140), as the vcpkg triplet builds the dependencies; SKSE itself needs
# the same Visual C++ redistributable, so players already have it.
set(CMAKE_MSVC_RUNTIME_LIBRARY MultiThreadedDLL)

# CommonLibSSE's exported config links these targets but does not find them itself (UD Native does the same).
find_package(directxtk CONFIG REQUIRED)
find_package(spdlog CONFIG REQUIRED)
find_package(CommonLibSSE CONFIG REQUIRED)

# Address Library IDs make the one DLL load on SE (1.5.97) and AE (1.6.x) runtimes.
add_commonlibsse_plugin(
    ${PROJECT_NAME}
    USE_ADDRESS_LIBRARY
    SOURCES
    src/main.cpp
    src/TemperProbe.cpp
)
target_precompile_headers(${PROJECT_NAME} PRIVATE src/PCH.h)
target_compile_definitions(${PROJECT_NAME} PRIVATE WIN32_LEAN_AND_MEAN NOMINMAX UNICODE _UNICODE)
