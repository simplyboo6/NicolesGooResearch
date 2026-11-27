# Static libraries against the dynamic MSVC runtime (as the sibling UD Native repo's x64-windows-static-md), built on
# Linux with clang-cl and the xwin SDK.
set(VCPKG_TARGET_ARCHITECTURE x64)
set(VCPKG_CRT_LINKAGE dynamic)
set(VCPKG_LIBRARY_LINKAGE static)
# VCPKG_CMAKE_SYSTEM_NAME stays unset: vcpkg means Windows desktop by an empty value, and ports' `windows` support
# expressions only match that. The chainloaded toolchain sets CMAKE_SYSTEM_NAME itself.
set(VCPKG_CHAINLOAD_TOOLCHAIN_FILE "${CMAKE_CURRENT_LIST_DIR}/../clang-cl-xwin.cmake")
set(VCPKG_ENV_PASSTHROUGH GOOBELT_NATIVE_CACHE GOOBELT_LLVM_BIN)
# Release only: the plugin never links debug libraries, and this halves dependency build time.
set(VCPKG_BUILD_TYPE release)

if(PORT STREQUAL "commonlibsse-gg")
    # The port's CMake builds its Catch2 test executable unless told not to, whatever vcpkg features are selected.
    # VR is off because the plugin targets SE and AE only; that also keeps openvr_api out of the link.
    set(VCPKG_CMAKE_CONFIGURE_OPTIONS -DBUILD_TESTS=OFF -DENABLE_SKYRIM_VR=OFF)
endif()
