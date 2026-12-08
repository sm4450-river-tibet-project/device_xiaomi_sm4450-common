# Modules removed from modules.load

`configs/modules/modules.load` listed 281 modules taken from the stock device.
This tree builds 151 of them. The rest are recorded here instead of being left in
a list no build can satisfy, because the load-list validator stops the kernel
build on every module it cannot find.

Nothing here was switched off to make a build pass: each entry either has no
source in this kernel tree, is not a loadable module in this tree, or ships under
a different name.

Removed: 111 entries. modules.load now has 177.

## Renamed, still shipped

    camcc-parrot.ko, camcc-ravelin.ko     -> camcc-sm4450.ko
    debugcc-parrot.ko, debugcc-ravelin.ko -> debugcc-sm4450.ko
    gpucc-parrot.ko, gpucc-ravelin.ko     -> gpucc-sm4450.ko
    fsa4480-i2c.ko                        -> fsa4480_i2c.ko
    qce50.ko                              -> qce50_dlkm.ko
    qcedev-mod.ko                         -> qcedev-mod_dlkm.ko
    tz_log.ko                             -> tz_log_dlkm.ko

The clock Makefiles in this tree emit the -sm4450 names; the qseecom and crypto
modules carry the _dlkm suffix.

### Audio (36) (36)

The audio-kernel external module produces none of these. It has no audio conf
for this platform (only bengal/gvm/holi), and the wcd/lpass/swr/q6 driver
sources are not in this kernel tree. Audio cannot be built from what is here.

    adsp_loader_dlkm.ko
    audio_pkt_dlkm.ko
    audio_prm_dlkm.ko
    audpkt_ion_dlkm.ko
    aw87xxx_dlkm.ko
    bt_fm_slim.ko
    btpower.ko
    fs15xx_dlkm.ko
    gpr_dlkm.ko
    hdmi_dlkm.ko
    lpass_cdc_dlkm.ko
    lpass_cdc_rx_macro_dlkm.ko
    lpass_cdc_tx_macro_dlkm.ko
    lpass_cdc_va_macro_dlkm.ko
    lpass_cdc_wsa2_macro_dlkm.ko
    lpass_cdc_wsa_macro_dlkm.ko
    machine_dlkm.ko
    mbhc_dlkm.ko
    pinctrl_lpi_dlkm.ko
    q6_dlkm.ko
    q6_notifier_dlkm.ko
    q6_pdr_dlkm.ko
    snd_event_dlkm.ko
    spf_core_dlkm.ko
    stub_dlkm.ko
    swr_ctrl_dlkm.ko
    swr_dlkm.ko
    swr_dmic_dlkm.ko
    swr_haptics_dlkm.ko
    wcd937x_dlkm.ko
    wcd937x_slave_dlkm.ko
    wcd938x_dlkm.ko
    wcd938x_slave_dlkm.ko
    wcd9xxx_dlkm.ko
    wcd_core_dlkm.ko
    wsa881x_dlkm.ko

### Xiaomi closed source (6) (6)

millet_* is Xiaomi's closed performance framework. No source exists in any
tree, including the 6.6 one.

    millet_binder.ko
    millet_core.ko
    millet_hs.ko
    millet_oem_cgroup.ko
    millet_pkg.ko
    millet_sig.ko

### Not loadable modules (3) (3)

CONFIG_ANDROID_BINDER_IPC is built in, and binderinfo/lzo have no module form
in this tree.

    binder_gki.ko
    binderinfo.ko
    lzo.ko

### Part of another module or another chip (6) (6)

glink_probe and qcom_sync_file are objects of qcom_glink and qcom_pmic_glink;
schgm-flash is an object of qpnp-smb5-main; qca_cld3_qca6490/qca6750 and
videocc-parrot belong to other chips.

    glink_probe.ko
    qca_cld3_qca6490.ko
    qca_cld3_qca6750.ko
    qcom_sync_file.ko
    schgm-flash.ko
    videocc-parrot.ko

### No source in this kernel tree (60) (60)

The drivers are absent from kernel/xiaomi/sky, so no configuration can build
them. Several matter on the stock device (qpnp-power-on, pwm-qti-lpg, msm_rng,
qcom_esoc); they need sources from Xiaomi's full 6.12 vendor tree.
A few of them (hyp_core_ctl, qpnp-pbs, qdss_bridge, plh_vendor, pmu_vendor,
pmu_scmi, qcom_ipc_lite, qcom_rimps, perf_helper, nfc_i2c) do have sources here
but no Kbuild entry that produces a standalone module, so they cannot be listed
as one either.

    binder_prio.ko
    bootinfo.ko
    camcc-parrot.ko
    camcc-ravelin.ko
    coresight-hwevent.ko
    cpufreq_stats_scmi.ko
    cpufreq_stats_vendor.ko
    cpumaxfreq.ko
    debugcc-parrot.ko
    debugcc-ravelin.ko
    fsa4480-i2c.ko
    gh_virtio_backend.ko
    gpucc-parrot.ko
    gpucc-ravelin.ko
    guestvm_loader.ko
    hdcp.ko
    hyp_core_ctl.ko
    icc-test.ko
    leds-qpnp-flash-v2.ko
    leds-qti-tri-led.ko
    mhi_dev_dtr.ko
    mhi_dev_netdev.ko
    msm_rng.ko
    msm_video.ko
    nfc_i2c.ko
    perf_helper.ko
    phy-qcom-ufs-qmp-14nm.ko
    phy-qcom-ufs-qmp-v3.ko
    phy-qcom-ufs-qmp-v4-anarok.ko
    phy-qcom-ufs-qmp-v4-cape.ko
    phy-qcom-ufs-qmp-v4-diwali.ko
    phy-qcom-ufs-qmp-v4-lahaina.ko
    plh_scmi.ko
    plh_vendor.ko
    pmu_scmi.ko
    pmu_vendor.ko
    pwm-qti-lpg.ko
    qce50.ko
    qcedev-mod.ko
    qcom_esoc.ko
    qcom_ipc_lite.ko
    qcom_rimps.ko
    qdss_bridge.ko
    qpnp-pbs.ko
    qpnp-power-on.ko
    qseecom-mod.ko
    qti-adc-tm.ko
    qti_battery_charger_main.ko
    radio-i2c-rtc6226-qca.ko
    rimps_log.ko
    rmnet_ctl.ko
    shared_rail_scmi.ko
    shared_rail_vendor.ko
    smcinvoke_mod.ko
    soc_sleep_stats.ko
    spmi-glink-debug.ko
    subsystem_sleep_stats.ko
    tz_log.ko
    usb_bam.ko
    usb_f_diag.ko



## Why audio cannot be turned back on with a config change

The `audio-kernel` external module produced no `.ko` at all. Three reasons, all in
that tree:

1. It has **no `Kbuild`** — only a Soong `Android.mk`/`Makefile`. The kbuild path
   (`make -C kernel M=<dir> modules`) reads `Kbuild`, finds none, and builds
   nothing. That alone explains zero audio modules.
2. The upstream `Kbuild` selects its configuration with
   `ifeq ($(CONFIG_ARCH_SUN), y)` -> `config/sunauto.conf`. This kernel sets
   `CONFIG_ARCH_RAVELIN`, so even with a Kbuild copied in, no conf would load.
3. That `Kbuild` also carries OnePlus paths and a subdirectory from another
   kernel tree: `-I$(AUDIO_ROOT)/../../../oplus/kernel/audio/oplus_audio_daemon`,
   `.../oplus/kernel/audio/codecs/sipa`, and `obj-y += oplus/` (a symlink into
   that tree). Those have to be stripped the same way as the WLAN platform
   driver.

To restore audio: bring in a complete `audio-kernel` for this platform, add a
`ravelin` conf equivalent to `sunauto.conf`, wire the Kbuild to
`CONFIG_ARCH_RAVELIN`, and drop the oplus pieces. Then re-add the 36 audio
entries to the load lists.

## The other two load lists

The same reconciliation was applied to the ramdisk lists, which had the same
problem: they carry the stock names (`gcc-parrot`, `pinctrl-parrot`,
`dispcc-parrot`, `qnoc-parrot`, `ufs_qcom`, `tmecom-intf`, ...) while this tree
builds the `-sm4450` names, so they were rewritten by the same rule.

`modules.load.vendorboot`: 93 -> 71 (9 renamed, 17 dropped).
Dropped because nothing in this tree builds them:

    sched-walt.ko
    mem-hooks.ko
    mem-offline.ko
    msm-geni-se.ko
    sdhci-msm-scaling.ko
    phy-qcom-ufs-qmp-v4-parrot.ko
    gh_arm_drv.ko
    regmap-spmi.ko
    rtc-pm8xxx.ko
    crypto-qti-common.ko
    crypto-qti-hwkm.ko
    hwkm.ko
    miev.ko
    mi_memory.ko
    simtray.ko
    trigger_panic.ko
    gaea.ko

`modules.load.recovery`: 315 -> 231 (19 renamed, 76 dropped).
Dropped:

    sched-walt.ko
    mem-hooks.ko
    mem-offline.ko
    msm-geni-se.ko
    sdhci-msm-scaling.ko
    phy-qcom-ufs-qmp-v4-parrot.ko
    gh_arm_drv.ko
    regmap-spmi.ko
    rtc-pm8xxx.ko
    crypto-qti-common.ko
    crypto-qti-hwkm.ko
    hwkm.ko
    miev.ko
    mi_memory.ko
    simtray.ko
    trigger_panic.ko
    gaea.ko
    lzo.ko
    lzo-rle.ko
    mhi_dev_netdev.ko
    mhi_dev_dtr.ko
    phy-qcom-ufs-qmp-v4-lahaina.ko
    phy-qcom-ufs-qmp-v4-diwali.ko
    phy-qcom-ufs-qmp-v4-cape.ko
    phy-qcom-ufs-qmp-v4-anarok.ko
    phy-qcom-ufs-qmp-v3.ko
    phy-qcom-ufs-qmp-14nm.ko
    pwm-qti-lpg.ko
    videocc-parrot.ko
    gpi.ko
    subsystem_sleep_stats.ko
    soc_sleep_stats.ko
    qcom_rimps.ko
    smcinvoke_mod.ko
    glink_probe.ko
    qpnp-pbs.ko
    guestvm_loader.ko
    hyp_core_ctl.ko
    rimps_log.ko
    plh_scmi.ko
    shared_rail_scmi.ko
    qdss_bridge.ko
    pmu_scmi.ko
    cpufreq_stats_scmi.ko
    qcom_sync_file.ko
    hung_task_enh.ko
    msm_rng.ko
    hdcp.ko
    qseecom-mod.ko
    bootinfo.ko
    perf_helper.ko
    nfc_i2c.ko
    spmi-glink-debug.ko
    usb_f_diag.ko
    qpnp-power-on.ko
    qcom_ipc_lite.ko
    radio-i2c-rtc6226-qca.ko
    qti_battery_charger_main.ko
    schgm-flash.ko
    qti-adc-tm.ko
    btpower.ko
    bt_fm_slim.ko
    cpumaxfreq.ko
    leds-qti-tri-led.ko
    leds-qpnp-flash-v2.ko
    pmu_vendor.ko
    plh_vendor.ko
    cpufreq_stats_vendor.ko
    shared_rail_vendor.ko
    binder_prio.ko
    ipa_fmwk.ko
    usb_bam.ko
    qcom_esoc.ko
    gh_virtio_backend.ko
    icc-test.ko
    coresight-hwevent.ko

`modules.load`: dropped lzo-rle.ko, hung_task_enh.ko, wsa883x_dlkm.ko

None of these are hidden: they are the drivers whose sources are absent from
kernel/xiaomi/sky. Anything that comes back needs the sources, not a config.
