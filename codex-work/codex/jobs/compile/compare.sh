#!/bin/bash
# Compiles the whole game against a small stand-in for Unity, once as it was and once as it is now. The stand-in lacks much of Unity, so both give errors: only the errors that are new matter.
# compare.sh <old game folder> <new game folder>
cd "$(dirname "$0")"; run() { dotnet build -c Release -o /tmp/compile-$2 -p:Game="$1" -p:IntermediateOutputPath=/tmp/compile-obj-$2/ -p:ErrorLimit=0 --nologo 2>&1 | grep -E "error CS" | sed -E 's/^.*Assets\/Aldermere\///; s/\([0-9,]+\)//; s/ \[.*$//' | sort -u > /tmp/compile-$2.txt; }
run "$1" old; run "$2" new; wc -l /tmp/compile-old.txt /tmp/compile-new.txt; echo "--- new errors"; comm -13 /tmp/compile-old.txt /tmp/compile-new.txt
