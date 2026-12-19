# Architecture

## Runtime components

### CrystalPlayerController
Owns movement and jumping. It reads legacy Input Manager axes and moves a CharacterController.

### SimpleFollowCamera
Follows a target Transform in LateUpdate so the camera updates after player movement.

### CrystalCollectible
Animates one collectible and raises the Collected event when a collider tagged Player enters its trigger. A guard prevents duplicate notifications before the object is destroyed.

### CrystalGameManager
Owns the session score. It subscribes to CrystalCollectible.Collected while enabled and raises ScoreChanged after incrementing the score.

### ScoreDisplay
Owns the visual representation of the score. It subscribes to the game manager's ScoreChanged event and removes the subscription when disabled.

## Editor tooling

CrystalArenaBuilder is located under Assets/Editor, so Unity excludes it from runtime builds. It creates the sample scene and material assets through the Unity Editor API.

## Design trade-offs

- The static collectible event keeps collectible objects independent from the game manager, but remains a global event. A larger game should use a dedicated event channel or injected collection service.
- The score UI uses the legacy UnityEngine.UI Text component for compatibility with the minimal project setup.
- The builder creates a Built-in Render Pipeline Standard material. A URP/HDRP version should use a pipeline-specific shader or configurable shader reference.
