#import <UIKit/UIKit.h>

extern "C" UIViewController *UnityGetGLViewController(void);
typedef void (*PetPhotoResult)(int);

// The picker holds its delegate weakly. Retain just one transaction through
// cancellation or dismissal, then release it before returning to the player.
@interface PetPhotoExport : NSObject <UIDocumentPickerDelegate, UIAdaptivePresentationControllerDelegate>
@property(nonatomic, assign) PetPhotoResult done;
@end

static PetPhotoExport *activeExport;

@implementation PetPhotoExport
- (void)finish:(int)status {
    if (self != activeExport) return;
    PetPhotoResult callback = self.done;
    activeExport = nil;
    callback(status);
}
- (void)documentPicker:(UIDocumentPickerViewController *)picker didPickDocumentsAtURLs:(NSArray<NSURL *> *)urls {
    [self finish:urls.count ? 1 : -1];
}
- (void)documentPickerWasCancelled:(UIDocumentPickerViewController *)picker {
    [self finish:0];
}
- (void)presentationControllerDidDismiss:(UIPresentationController *)controller {
    [self finish:0];
}
@end

extern "C" void PetExportPNG(const char *path, PetPhotoResult callback) {
    NSString *file = [NSString stringWithUTF8String:path];
    dispatch_async(dispatch_get_main_queue(), ^{
        UIViewController *player = UnityGetGLViewController();
        if (activeExport || !player.view.window || player.presentedViewController ||
            ![NSFileManager.defaultManager fileExistsAtPath:file]) {
            callback(-1);
            return;
        }
        NSURL *image = [NSURL fileURLWithPath:file];
        UIDocumentPickerViewController *picker = [[UIDocumentPickerViewController alloc]
            initForExportingURLs:@[image] asCopy:YES];
        activeExport = [PetPhotoExport new];
        activeExport.done = callback;
        picker.delegate = activeExport;
        picker.presentationController.delegate = activeExport;
        [player presentViewController:picker animated:YES completion:nil];
    });
}
