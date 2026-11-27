# DirectXTK's SimpleMath as a static library; the rest of DirectXTK (effects, shaders, audio, input) is not built.
cmake_minimum_required(VERSION 3.21)
project(DirectXTK LANGUAGES CXX)

find_package(directxmath CONFIG REQUIRED)

set(DXTK_ROOT "${CMAKE_CURRENT_SOURCE_DIR}/..")
add_library(DirectXTK STATIC "${DXTK_ROOT}/Src/SimpleMath.cpp")
target_include_directories(DirectXTK
    PUBLIC
    "$<BUILD_INTERFACE:${DXTK_ROOT}/Inc>"
    "$<INSTALL_INTERFACE:include/directxtk>"
    PRIVATE
    "${DXTK_ROOT}/Src")
target_compile_features(DirectXTK PUBLIC cxx_std_17)
# Src/pch.h refuses anything older than Windows 8.1; upstream builds for Windows 10 as well.
target_compile_definitions(DirectXTK PRIVATE _UNICODE UNICODE _WIN32_WINNT=0x0A00)
target_link_libraries(DirectXTK PUBLIC Microsoft::DirectXMath)

install(TARGETS DirectXTK EXPORT DirectXTK-targets ARCHIVE DESTINATION lib)
install(EXPORT DirectXTK-targets NAMESPACE Microsoft:: DESTINATION share/directxtk)
install(FILES "${DXTK_ROOT}/Inc/SimpleMath.h" "${DXTK_ROOT}/Inc/SimpleMath.inl" DESTINATION include/directxtk)
install(FILES directxtk-config.cmake DESTINATION share/directxtk)
