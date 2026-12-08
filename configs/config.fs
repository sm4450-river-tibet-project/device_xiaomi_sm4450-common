[AID_VENDOR_QTI_DIAG]
value: 2901

[AID_VENDOR_QDSS]
value: 2902

[AID_VENDOR_RFS]
value: 2903

[AID_VENDOR_RFS_SHARED]
value: 2904

[AID_VENDOR_QRTR]
value: 2905

[AID_VENDOR_QTR]
value: 2909

[vendor/bin/pm-service]
mode: 0755
user: AID_SYSTEM
group: AID_SYSTEM
caps: 0

# Stock MIUI runs this shell script from init (service vendor.modprobe);
# PRODUCT_COPY_FILES installs it 0644, which makes execve fail with EACCES.
[vendor/bin/vendor_modprobe.sh]
mode: 0755
user: AID_ROOT
group: AID_SHELL
caps: 0
