// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

#import <Foundation/Foundation.h>
#include <string.h>

extern "C" {
    const char* GetiOSBuildNumber()
    {
        @autoreleasepool {
            NSString* buildNumber = [[[NSBundle mainBundle] infoDictionary] objectForKey:@"CFBundleVersion"];
            return strdup([buildNumber UTF8String]);
        }
    }
}