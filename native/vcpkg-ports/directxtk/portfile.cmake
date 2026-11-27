# Overlay for the registry's directxtk port. Upstream's build compiles the library's HLSL shaders with
# CompileShaders.cmd and fxc.exe, neither of which exists on a Linux host. CommonLibSSE-GG uses only SimpleMath
# (include/RE/S/State.h includes <SimpleMath.h>), so this port builds that one translation unit from the same
# release (tag and hash as the registry port) and exports the same Microsoft::DirectXTK target.
set(DIRECTXTK_TAG oct2025)

vcpkg_check_linkage(ONLY_STATIC_LIBRARY)

vcpkg_from_github(
    OUT_SOURCE_PATH SOURCE_PATH
    REPO Microsoft/DirectXTK
    REF ${DIRECTXTK_TAG}
    SHA512 3be2fce3c3a34a22b7bdfda914ca45930c5b979bb467530b8cbb510c0f58485056c285ff86ddaecbc5aac95ae67f0b92c4e1dd8261cee4a87cf3e7056329ac28
    HEAD_REF main
)

file(COPY "${CMAKE_CURRENT_LIST_DIR}/simplemath/CMakeLists.txt" "${CMAKE_CURRENT_LIST_DIR}/simplemath/directxtk-config.cmake"
    DESTINATION "${SOURCE_PATH}/simplemath")

vcpkg_cmake_configure(SOURCE_PATH "${SOURCE_PATH}/simplemath")
vcpkg_cmake_install()
vcpkg_cmake_config_fixup(CONFIG_PATH share/directxtk)

vcpkg_install_copyright(FILE_LIST "${SOURCE_PATH}/LICENSE")
