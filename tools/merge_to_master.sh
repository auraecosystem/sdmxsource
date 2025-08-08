#!/bin/bash

set -e
set -u

if [[ $# != 1 ]]; then
    echo "USAGE: $0 <version to merge to master>"
    exit 2
fi

NEW_VERSION=$1

git checkout master
git pull
git merge "$NEW_VERSION"
if [[ $NEW_VERSION =~ SDMXRI ]]; then
  git reset --merge ORIG_HEAD
else
  echo git push
fi
git checkout "$NEW_VERSION"

