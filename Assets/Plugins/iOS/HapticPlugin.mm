#import <Foundation/Foundation.h>
#import <UIKit/UIKit.h>

extern "C" {
    // Interface for Impact Feedback (Light, Medium, Heavy)
    void _PlayTapticImpact(int style) {
        // style: 0 = Light, 1 = Medium, 2 = Heavy
        if (@available(iOS 10.0, *)) {
            UIImpactFeedbackGenerator *generator = [[UIImpactFeedbackGenerator alloc] initWithStyle:(UIImpactFeedbackStyle)style];
            [generator prepare];
            [generator impactOccurred];
            generator = nil;
        }
    }

    // Interface for Notification Feedback (Success, Warning, Error)
    void _PlayTapticNotification(int type) {
        // type: 0 = Success, 1 = Warning, 2 = Error
        if (@available(iOS 10.0, *)) {
            UINotificationFeedbackGenerator *generator = [[UINotificationFeedbackGenerator alloc] init];
            [generator prepare];
            [generator notificationOccurred:(UINotificationFeedbackType)type];
            generator = nil;
        }
    }
    
    // Interface for Selection Feedback (Tiny tick)
    void _PlayTapticSelection() {
        if (@available(iOS 10.0, *)) {
            UISelectionFeedbackGenerator *generator = [[UISelectionFeedbackGenerator alloc] init];
            [generator prepare];
            [generator selectionChanged];
            generator = nil;
        }
    }
}